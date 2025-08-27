using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using A3sist.Models;

namespace A3sist.Services
{
    public class ChatService : IChatService
    {
        private readonly IModelManagementService _modelService;
        private readonly IRAGEngineService _ragService;
        private readonly IA3sistConfigurationService _configService;
        private readonly List<ChatMessage> _chatHistory;
        private readonly object _lockObject = new object();
        private string _activeChatModelId;

        public event EventHandler<ChatMessageReceivedEventArgs> MessageReceived;

        public ChatService(
            IModelManagementService modelService,
            IRAGEngineService ragService,
            IA3sistConfigurationService configService)
        {
            _modelService = modelService;
            _ragService = ragService;
            _configService = configService;
            _chatHistory = new List<ChatMessage>();

            LoadChatHistoryAsync();
        }

        public async Task<ChatResponse> SendMessageAsync(ChatMessage message)
        {
            try
            {
                // Add user message to history
                message.Id = Guid.NewGuid().ToString();
                message.Timestamp = DateTime.UtcNow;
                message.Sender = MessageSender.User;

                lock (_lockObject)
                {
                    _chatHistory.Add(message);
                }

                // Get active model
                var activeModel = await GetActiveChatModelAsync();
                if (string.IsNullOrEmpty(activeModel))
                {
                    return new ChatResponse
                    {
                        Success = false,
                        Error = "No active chat model configured"
                    };
                }

                var startTime = DateTime.UtcNow;

                // Enhance prompt with RAG context if enabled
                var enhancedPrompt = await EnhancePromptWithRAGAsync(message.Content);

                // Build conversation context
                var conversationContext = BuildConversationContext(enhancedPrompt);

                // Send request to model
                var modelRequest = new ModelRequest
                {
                    Prompt = enhancedPrompt,
                    SystemMessage = conversationContext,
                    MaxTokens = await _configService.GetSettingAsync("models.maxTokens", 2048),
                    Temperature = await _configService.GetSettingAsync("models.temperature", 0.7)
                };

                var modelResponse = await _modelService.SendRequestAsync(modelRequest);

                if (!modelResponse.Success)
                {
                    return new ChatResponse
                    {
                        Success = false,
                        Error = modelResponse.Error,
                        ProcessingTime = DateTime.UtcNow - startTime
                    };
                }

                // Create assistant response
                var assistantMessage = new ChatMessage
                {
                    Id = Guid.NewGuid().ToString(),
                    Content = modelResponse.Content,
                    Sender = MessageSender.Assistant,
                    Timestamp = DateTime.UtcNow,
                    ModelUsed = activeModel,
                    IsCode = DetectIfCodeResponse(modelResponse.Content)
                };

                lock (_lockObject)
                {
                    _chatHistory.Add(assistantMessage);
                }

                // Trim history if needed
                await TrimChatHistoryAsync();

                // Save updated history
                await SaveChatHistoryAsync();

                // Notify listeners
                MessageReceived?.Invoke(this, new ChatMessageReceivedEventArgs
                {
                    Message = assistantMessage
                });

                return new ChatResponse
                {
                    Message = assistantMessage,
                    Success = true,
                    ProcessingTime = DateTime.UtcNow - startTime
                };
            }
            catch (Exception ex)
            {
                return new ChatResponse
                {
                    Success = false,
                    Error = ex.Message
                };
            }
        }

        public async Task<IEnumerable<ChatMessage>> GetChatHistoryAsync()
        {
            lock (_lockObject)
            {
                return _chatHistory.ToList();
            }
        }

        public async Task ClearChatHistoryAsync()
        {
            lock (_lockObject)
            {
                _chatHistory.Clear();
            }

            await SaveChatHistoryAsync();
        }

        public async Task<bool> SetChatModelAsync(string modelId)
        {
            var models = await _modelService.GetAvailableModelsAsync();
            var model = models.FirstOrDefault(m => m.Id == modelId);

            if (model == null || !model.IsAvailable)
                return false;

            _activeChatModelId = modelId;
            await _configService.SetSettingAsync("chat.activeModelId", modelId);
            return true;
        }

        public async Task<string> GetActiveChatModelAsync()
        {
            if (string.IsNullOrEmpty(_activeChatModelId))
            {
                _activeChatModelId = await _configService.GetSettingAsync<string>("chat.activeModelId");
                
                // If still null, use the active model from model management service
                if (string.IsNullOrEmpty(_activeChatModelId))
                {
                    var activeModel = await _modelService.GetActiveModelAsync();
                    _activeChatModelId = activeModel?.Id;
                }
            }

            return _activeChatModelId;
        }

        private async Task<string> EnhancePromptWithRAGAsync(string originalPrompt)
        {
            try
            {
                var ragEnabled = await _configService.GetSettingAsync("rag.enabled", true);
                if (!ragEnabled)
                    return originalPrompt;

                // Search for relevant context
                var maxResults = await _configService.GetSettingAsync("rag.maxResults", 5);
                var searchResults = await _ragService.SearchAsync(originalPrompt, maxResults);

                if (!searchResults.Any())
                    return originalPrompt;

                // Build enhanced prompt with context
                var contextBuilder = new System.Text.StringBuilder();
                contextBuilder.AppendLine("Based on the following relevant code and documentation:");
                contextBuilder.AppendLine();

                foreach (var result in searchResults.Take(3)) // Limit to top 3 results
                {
                    contextBuilder.AppendLine($"**From {result.Metadata.GetValueOrDefault("path", "unknown")}:**");
                    contextBuilder.AppendLine("```");
                    contextBuilder.AppendLine(result.Content);
                    contextBuilder.AppendLine("```");
                    contextBuilder.AppendLine();
                }

                contextBuilder.AppendLine("**User Question:**");
                contextBuilder.AppendLine(originalPrompt);

                return contextBuilder.ToString();
            }
            catch
            {
                // If RAG fails, return original prompt
                return originalPrompt;
            }
        }

        private string BuildConversationContext(string currentPrompt)
        {
            var systemMessage = "You are A3sist, an intelligent code assistant specialized in helping developers with coding tasks. " +
                               "You have expertise in C#, .NET, and many other programming languages. " +
                               "Provide helpful, accurate, and concise responses. " +
                               "When showing code, use proper formatting and include relevant comments. " +
                               "If you're unsure about something, say so rather than guessing.";

            // Add recent conversation context (last 5 messages)
            var recentMessages = new List<ChatMessage>();
            lock (_lockObject)
            {
                recentMessages = _chatHistory.TakeLast(10).ToList();
            }

            if (recentMessages.Any())
            {
                systemMessage += "\n\nRecent conversation context:\n";
                foreach (var msg in recentMessages.Take(5))
                {
                    var sender = msg.Sender == MessageSender.User ? "User" : "Assistant";
                    systemMessage += $"{sender}: {TruncateMessage(msg.Content, 200)}\n";
                }
            }

            return systemMessage;
        }

        private bool DetectIfCodeResponse(string content)
        {
            // Simple heuristics to detect if response contains code
            var codeIndicators = new[]
            {
                "```", "class ", "public ", "private ", "void ", "string ", "int ", "var ",
                "function", "const ", "let ", "def ", "import ", "using ", "#include",
                "  {", "  }", "  if (", "  for (", "  while (", "  try ", "  catch "
            };

            return codeIndicators.Any(indicator => content.Contains(indicator, StringComparison.OrdinalIgnoreCase));
        }

        private string TruncateMessage(string message, int maxLength)
        {
            if (message.Length <= maxLength)
                return message;

            return message.Substring(0, maxLength - 3) + "...";
        }

        private async Task TrimChatHistoryAsync()
        {
            var maxHistory = await _configService.GetSettingAsync("chat.maxHistory", 100);
            
            lock (_lockObject)
            {
                if (_chatHistory.Count > maxHistory)
                {
                    var messagesToRemove = _chatHistory.Count - maxHistory;
                    _chatHistory.RemoveRange(0, messagesToRemove);
                }
            }
        }

        private async Task SaveChatHistoryAsync()
        {
            var saveHistory = await _configService.GetSettingAsync("chat.saveHistory", true);
            if (!saveHistory)
                return;

            List<ChatMessage> historyToSave;
            lock (_lockObject)
            {
                historyToSave = _chatHistory.ToList();
            }

            await _configService.SetSettingAsync("chat.history", historyToSave);
        }

        private async Task LoadChatHistoryAsync()
        {
            try
            {
                var savedHistory = await _configService.GetSettingAsync<List<ChatMessage>>("chat.history");
                if (savedHistory != null)
                {
                    lock (_lockObject)
                    {
                        _chatHistory.AddRange(savedHistory);
                    }
                }
            }
            catch
            {
                // If loading fails, start with empty history
            }
        }
    }

    // Additional services for autocomplete and refactoring
    public class AutoCompleteService : IAutoCompleteService
    {
        private readonly IModelManagementService _modelService;
        private readonly ICodeAnalysisService _codeAnalysisService;
        private readonly IA3sistConfigurationService _configService;

        public AutoCompleteService(
            IModelManagementService modelService,
            ICodeAnalysisService codeAnalysisService,
            IA3sistConfigurationService configService)
        {
            _modelService = modelService;
            _codeAnalysisService = codeAnalysisService;
            _configService = configService;
        }

        public async Task<IEnumerable<CompletionItem>> GetCompletionsAsync(string code, int position, string language)
        {
            var isEnabled = await IsAutoCompleteEnabledAsync();
            if (!isEnabled)
                return new List<CompletionItem>();

            try
            {
                // Extract context around cursor position
                var context = await _codeAnalysisService.ExtractContextAsync(code, position);
                
                // Build prompt for completion
                var prompt = BuildCompletionPrompt(code, position, context, language);
                
                // Get suggestions from model
                var modelRequest = new ModelRequest
                {
                    Prompt = prompt,
                    SystemMessage = "You are a code completion assistant. Provide concise, accurate code completions.",
                    MaxTokens = 150,
                    Temperature = 0.3
                };

                var response = await _modelService.SendRequestAsync(modelRequest);
                if (!response.Success)
                    return new List<CompletionItem>();

                return ParseCompletionResponse(response.Content, language);
            }
            catch
            {
                return new List<CompletionItem>();
            }
        }

        public async Task<bool> IsAutoCompleteEnabledAsync()
        {
            return await _configService.GetSettingAsync("autocomplete.enabled", true);
        }

        public async Task SetAutoCompleteEnabledAsync(bool enabled)
        {
            await _configService.SetSettingAsync("autocomplete.enabled", enabled);
        }

        public async Task<CompletionSettings> GetCompletionSettingsAsync()
        {
            return new CompletionSettings
            {
                Enabled = await _configService.GetSettingAsync("autocomplete.enabled", true),
                TriggerCharacterCount = await _configService.GetSettingAsync("autocomplete.triggerCharacterCount", 3),
                MaxSuggestions = await _configService.GetSettingAsync("autocomplete.maxSuggestions", 10),
                MinConfidence = await _configService.GetSettingAsync("autocomplete.minConfidence", 0.6),
                IncludeSnippets = await _configService.GetSettingAsync("autocomplete.includeSnippets", true),
                AutoInsert = await _configService.GetSettingAsync("autocomplete.autoInsert", false)
            };
        }

        public async Task SetCompletionSettingsAsync(CompletionSettings settings)
        {
            await _configService.SetSettingAsync("autocomplete.enabled", settings.Enabled);
            await _configService.SetSettingAsync("autocomplete.triggerCharacterCount", settings.TriggerCharacterCount);
            await _configService.SetSettingAsync("autocomplete.maxSuggestions", settings.MaxSuggestions);
            await _configService.SetSettingAsync("autocomplete.minConfidence", settings.MinConfidence);
            await _configService.SetSettingAsync("autocomplete.includeSnippets", settings.IncludeSnippets);
            await _configService.SetSettingAsync("autocomplete.autoInsert", settings.AutoInsert);
        }

        private string BuildCompletionPrompt(string code, int position, CodeContext context, string language)
        {
            var beforeCursor = code.Substring(0, position);
            var afterCursor = code.Substring(position);

            return $@"Complete the following {language} code at the cursor position (marked with <CURSOR>):

```{language}
{beforeCursor}<CURSOR>{afterCursor}
```

Context:
- Current method: {context.CurrentMethod ?? "unknown"}
- Current class: {context.CurrentClass ?? "unknown"}
- Language: {language}

Provide only the completion text without any explanation or additional formatting.";
        }

        private IEnumerable<CompletionItem> ParseCompletionResponse(string response, string language)
        {
            var completions = new List<CompletionItem>();

            // Simple parsing - split by lines and create completion items
            var lines = response.Split('\n', StringSplitOptions.RemoveEmptyEntries);
            
            foreach (var line in lines.Take(5)) // Limit to 5 completions
            {
                var trimmedLine = line.Trim();
                if (!string.IsNullOrEmpty(trimmedLine) && !trimmedLine.StartsWith("```"))
                {
                    completions.Add(new CompletionItem
                    {
                        Label = trimmedLine,
                        InsertText = trimmedLine,
                        Kind = DetermineCompletionKind(trimmedLine, language),
                        Confidence = 0.8,
                        Priority = completions.Count
                    });
                }
            }

            return completions;
        }

        private CompletionItemKind DetermineCompletionKind(string text, string language)
        {
            if (text.Contains("(") && text.Contains(")"))
                return CompletionItemKind.Method;
            if (text.Contains("class "))
                return CompletionItemKind.Class;
            if (text.Contains("interface "))
                return CompletionItemKind.Interface;
            if (text.Contains("var ") || text.Contains("let ") || text.Contains("const "))
                return CompletionItemKind.Variable;
            
            return CompletionItemKind.Text;
        }
    }

    public class RefactoringService : IRefactoringService
    {
        private readonly IModelManagementService _modelService;
        private readonly ICodeAnalysisService _codeAnalysisService;
        private readonly IA3sistConfigurationService _configService;
        private readonly Dictionary<string, RefactoringResult> _refactoringHistory;

        public RefactoringService(
            IModelManagementService modelService,
            ICodeAnalysisService codeAnalysisService,
            IA3sistConfigurationService configService)
        {
            _modelService = modelService;
            _codeAnalysisService = codeAnalysisService;
            _configService = configService;
            _refactoringHistory = new Dictionary<string, RefactoringResult>();
        }

        public async Task<IEnumerable<RefactoringSuggestion>> GetRefactoringSuggestionsAsync(string code, string language)
        {
            try
            {
                var context = await _codeAnalysisService.ExtractContextAsync(code, 0);
                var issues = await _codeAnalysisService.AnalyzeCodeAsync(code, language);

                var prompt = BuildRefactoringPrompt(code, language, context, issues);

                var modelRequest = new ModelRequest
                {
                    Prompt = prompt,
                    SystemMessage = "You are a code refactoring expert. Analyze code and suggest improvements for readability, performance, and maintainability.",
                    MaxTokens = 1000,
                    Temperature = 0.5
                };

                var response = await _modelService.SendRequestAsync(modelRequest);
                if (!response.Success)
                    return new List<RefactoringSuggestion>();

                return ParseRefactoringSuggestions(response.Content, code);
            }
            catch
            {
                return new List<RefactoringSuggestion>();
            }
        }

        public async Task<RefactoringResult> ApplyRefactoringAsync(RefactoringSuggestion suggestion)
        {
            try
            {
                var result = new RefactoringResult
                {
                    Id = Guid.NewGuid().ToString(),
                    Success = true,
                    ModifiedCode = suggestion.RefactoredCode,
                    ChangedFiles = new List<string> { "current_file" }
                };

                _refactoringHistory[result.Id] = result;
                return result;
            }
            catch (Exception ex)
            {
                return new RefactoringResult
                {
                    Id = Guid.NewGuid().ToString(),
                    Success = false,
                    Error = ex.Message
                };
            }
        }

        public async Task<RefactoringPreview> PreviewRefactoringAsync(RefactoringSuggestion suggestion)
        {
            return new RefactoringPreview
            {
                Id = suggestion.Id,
                OriginalCode = suggestion.OriginalCode,
                PreviewCode = suggestion.RefactoredCode,
                Changes = GenerateChanges(suggestion.OriginalCode, suggestion.RefactoredCode)
            };
        }

        public async Task<bool> RollbackRefactoringAsync(string refactoringId)
        {
            return _refactoringHistory.ContainsKey(refactoringId);
        }

        public async Task<IEnumerable<CodeCleanupSuggestion>> GetCleanupSuggestionsAsync(string code, string language)
        {
            var suggestions = new List<CodeCleanupSuggestion>();

            // Add some basic cleanup suggestions
            if (code.Contains("using System;") && code.Contains("using System.Linq;"))
            {
                suggestions.Add(new CodeCleanupSuggestion
                {
                    Id = Guid.NewGuid().ToString(),
                    Title = "Remove unused using statements",
                    Description = "Remove unnecessary using statements to clean up the code",
                    Type = CleanupType.RemoveUnusedUsings,
                    OriginalCode = code,
                    CleanedCode = code // Would implement actual cleanup logic
                });
            }

            return suggestions;
        }

        private string BuildRefactoringPrompt(string code, string language, CodeContext context, IEnumerable<CodeIssue> issues)
        {
            var prompt = $@"Analyze the following {language} code and suggest refactoring improvements:

```{language}
{code}
```

Context:
- Current method: {context.CurrentMethod ?? "unknown"}
- Current class: {context.CurrentClass ?? "unknown"}

Issues found:
{string.Join("\n", issues.Select(i => $"- {i.Message}"))}

Suggest specific refactoring improvements for:
1. Code readability
2. Performance optimization
3. Best practices compliance
4. Maintainability

Format your response as numbered suggestions with before/after code examples.";

            return prompt;
        }

        private IEnumerable<RefactoringSuggestion> ParseRefactoringSuggestions(string response, string originalCode)
        {
            var suggestions = new List<RefactoringSuggestion>();
            
            // Simple parsing - in a real implementation, you'd have more sophisticated parsing
            suggestions.Add(new RefactoringSuggestion
            {
                Id = Guid.NewGuid().ToString(),
                Title = "AI-suggested refactoring",
                Description = "Refactoring suggestion from AI model",
                OriginalCode = originalCode,
                RefactoredCode = response,
                Type = RefactoringType.OptimizeUsings,
                Priority = 1
            });

            return suggestions;
        }

        private List<CodeChange> GenerateChanges(string original, string refactored)
        {
            // Simple diff - in a real implementation, you'd use a proper diff algorithm
            return new List<CodeChange>
            {
                new CodeChange
                {
                    StartLine = 1,
                    EndLine = 1,
                    OriginalText = original,
                    NewText = refactored,
                    Type = ChangeType.Modification
                }
            };
        }
    }
}