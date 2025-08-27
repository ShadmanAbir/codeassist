using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace A3sist.Services
{
    /// <summary>
    /// Main configuration service for A3sist settings
    /// </summary>
    public interface IA3sistConfigurationService
    {
        Task<bool> SaveConfigurationAsync();
        Task<bool> LoadConfigurationAsync();
        Task<T> GetSettingAsync<T>(string key, T defaultValue = default);
        Task SetSettingAsync<T>(string key, T value);
        event EventHandler<ConfigurationChangedEventArgs> ConfigurationChanged;
    }

    /// <summary>
    /// Service for managing local and remote AI models
    /// </summary>
    public interface IModelManagementService
    {
        Task<IEnumerable<ModelInfo>> GetAvailableModelsAsync();
        Task<ModelInfo> GetActiveModelAsync();
        Task<bool> SetActiveModelAsync(string modelId);
        Task<bool> AddModelAsync(ModelInfo model);
        Task<bool> RemoveModelAsync(string modelId);
        Task<bool> TestModelConnectionAsync(string modelId);
        Task<ModelResponse> SendRequestAsync(ModelRequest request);
        event EventHandler<ModelChangedEventArgs> ActiveModelChanged;
    }

    /// <summary>
    /// Service for MCP (Model Control Protocol) client operations
    /// </summary>
    public interface IMCPClientService
    {
        Task<bool> ConnectToServerAsync(MCPServerInfo serverInfo);
        Task<bool> DisconnectFromServerAsync(string serverId);
        Task<MCPResponse> SendRequestAsync(MCPRequest request);
        Task<IEnumerable<MCPServerInfo>> GetAvailableServersAsync();
        Task<IEnumerable<string>> GetAvailableToolsAsync(string serverId);
        Task<bool> TestServerConnectionAsync(string serverId);
        event EventHandler<MCPServerStatusChangedEventArgs> ServerStatusChanged;
    }

    /// <summary>
    /// Service for RAG (Retrieval-Augmented Generation) operations
    /// </summary>
    public interface IRAGEngineService
    {
        Task<bool> IndexWorkspaceAsync(string workspacePath);
        Task<IEnumerable<SearchResult>> SearchAsync(string query, int maxResults = 10);
        Task<bool> AddDocumentAsync(string documentPath, string content);
        Task<bool> RemoveDocumentAsync(string documentPath);
        Task<IndexingStatus> GetIndexingStatusAsync();
        Task<bool> ConfigureLocalRAGAsync(LocalRAGConfig config);
        Task<bool> ConfigureRemoteRAGAsync(RemoteRAGConfig config);
        event EventHandler<IndexingProgressEventArgs> IndexingProgress;
    }

    /// <summary>
    /// Service for code analysis and language detection
    /// </summary>
    public interface ICodeAnalysisService
    {
        Task<string> DetectLanguageAsync(string code, string fileName = null);
        Task<CodeContext> ExtractContextAsync(string code, int position);
        Task<IEnumerable<CodeIssue>> AnalyzeCodeAsync(string code, string language);
        Task<SyntaxTree> GetSyntaxTreeAsync(string code, string language);
        Task<IEnumerable<string>> GetSupportedLanguagesAsync();
    }

    /// <summary>
    /// Service for chat functionality with AI models
    /// </summary>
    public interface IChatService
    {
        Task<ChatResponse> SendMessageAsync(ChatMessage message);
        Task<IEnumerable<ChatMessage>> GetChatHistoryAsync();
        Task ClearChatHistoryAsync();
        Task<bool> SetChatModelAsync(string modelId);
        Task<string> GetActiveChatModelAsync();
        event EventHandler<ChatMessageReceivedEventArgs> MessageReceived;
    }

    /// <summary>
    /// Service for code refactoring operations
    /// </summary>
    public interface IRefactoringService
    {
        Task<IEnumerable<RefactoringSuggestion>> GetRefactoringSuggestionsAsync(string code, string language);
        Task<RefactoringResult> ApplyRefactoringAsync(RefactoringSuggestion suggestion);
        Task<RefactoringPreview> PreviewRefactoringAsync(RefactoringSuggestion suggestion);
        Task<bool> RollbackRefactoringAsync(string refactoringId);
        Task<IEnumerable<CodeCleanupSuggestion>> GetCleanupSuggestionsAsync(string code, string language);
    }

    /// <summary>
    /// Service for AI-powered autocomplete functionality
    /// </summary>
    public interface IAutoCompleteService
    {
        Task<IEnumerable<CompletionItem>> GetCompletionsAsync(string code, int position, string language);
        Task<bool> IsAutoCompleteEnabledAsync();
        Task SetAutoCompleteEnabledAsync(bool enabled);
        Task<CompletionSettings> GetCompletionSettingsAsync();
        Task SetCompletionSettingsAsync(CompletionSettings settings);
    }
}

namespace A3sist.Models
{
    public class ConfigurationChangedEventArgs : EventArgs
    {
        public string Key { get; set; }
        public object OldValue { get; set; }
        public object NewValue { get; set; }
    }

    public class ModelInfo
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Provider { get; set; }
        public ModelType Type { get; set; }
        public string Endpoint { get; set; }
        public string ApiKey { get; set; }
        public int MaxTokens { get; set; }
        public double Temperature { get; set; }
        public bool IsAvailable { get; set; }
        public DateTime LastTested { get; set; }
    }

    public enum ModelType
    {
        Local,
        Remote
    }

    public class ModelRequest
    {
        public string Prompt { get; set; }
        public string SystemMessage { get; set; }
        public int MaxTokens { get; set; }
        public double Temperature { get; set; }
        public Dictionary<string, object> Parameters { get; set; }
    }

    public class ModelResponse
    {
        public string Content { get; set; }
        public bool Success { get; set; }
        public string Error { get; set; }
        public TimeSpan ProcessingTime { get; set; }
        public int TokensUsed { get; set; }
    }

    public class ModelChangedEventArgs : EventArgs
    {
        public ModelInfo PreviousModel { get; set; }
        public ModelInfo NewModel { get; set; }
    }

    public class MCPServerInfo
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Endpoint { get; set; }
        public string ApiKey { get; set; }
        public MCPServerType Type { get; set; }
        public bool IsConnected { get; set; }
        public List<string> SupportedTools { get; set; }
    }

    public enum MCPServerType
    {
        Local,
        Remote
    }

    public class MCPRequest
    {
        public string Method { get; set; }
        public Dictionary<string, object> Parameters { get; set; }
        public string Id { get; set; }
    }

    public class MCPResponse
    {
        public object Result { get; set; }
        public MCPError Error { get; set; }
        public string Id { get; set; }
        public bool Success { get; set; }
    }

    public class MCPError
    {
        public int Code { get; set; }
        public string Message { get; set; }
        public object Data { get; set; }
    }

    public class MCPServerStatusChangedEventArgs : EventArgs
    {
        public string ServerId { get; set; }
        public bool IsConnected { get; set; }
        public string StatusMessage { get; set; }
    }

    public class SearchResult
    {
        public string DocumentId { get; set; }
        public string Content { get; set; }
        public double Score { get; set; }
        public Dictionary<string, object> Metadata { get; set; }
    }

    public class IndexingStatus
    {
        public bool IsIndexing { get; set; }
        public double Progress { get; set; }
        public string CurrentFile { get; set; }
        public int FilesProcessed { get; set; }
        public int TotalFiles { get; set; }
        public TimeSpan EstimatedTimeRemaining { get; set; }
    }

    public class LocalRAGConfig
    {
        public string VectorStoreType { get; set; }
        public string DatabasePath { get; set; }
        public string EmbeddingModel { get; set; }
        public int EmbeddingDimensions { get; set; }
        public double SimilarityThreshold { get; set; }
    }

    public class RemoteRAGConfig
    {
        public string Provider { get; set; }
        public string Endpoint { get; set; }
        public string ApiKey { get; set; }
        public string IndexName { get; set; }
        public string EmbeddingModel { get; set; }
    }

    public class IndexingProgressEventArgs : EventArgs
    {
        public IndexingStatus Status { get; set; }
    }

    public class CodeContext
    {
        public string Language { get; set; }
        public string SurroundingCode { get; set; }
        public string CurrentMethod { get; set; }
        public string CurrentClass { get; set; }
        public List<string> UsingStatements { get; set; }
        public Dictionary<string, object> Metadata { get; set; }
    }

    public class CodeIssue
    {
        public string Id { get; set; }
        public string Message { get; set; }
        public IssueSeverity Severity { get; set; }
        public int Line { get; set; }
        public int Column { get; set; }
        public string SuggestedFix { get; set; }
    }

    public enum IssueSeverity
    {
        Info,
        Warning,
        Error
    }

    public class SyntaxTree
    {
        public object Root { get; set; }
        public string Language { get; set; }
        public List<SyntaxNode> Nodes { get; set; }
    }

    public class SyntaxNode
    {
        public string Type { get; set; }
        public string Text { get; set; }
        public int Start { get; set; }
        public int End { get; set; }
        public List<SyntaxNode> Children { get; set; }
    }

    public class ChatMessage
    {
        public string Id { get; set; }
        public string Content { get; set; }
        public MessageSender Sender { get; set; }
        public DateTime Timestamp { get; set; }
        public string ModelUsed { get; set; }
        public bool IsCode { get; set; }
    }

    public enum MessageSender
    {
        User,
        Assistant
    }

    public class ChatResponse
    {
        public ChatMessage Message { get; set; }
        public bool Success { get; set; }
        public string Error { get; set; }
        public TimeSpan ProcessingTime { get; set; }
    }

    public class ChatMessageReceivedEventArgs : EventArgs
    {
        public ChatMessage Message { get; set; }
    }

    public class RefactoringSuggestion
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string OriginalCode { get; set; }
        public string RefactoredCode { get; set; }
        public RefactoringType Type { get; set; }
        public int Priority { get; set; }
    }

    public enum RefactoringType
    {
        ExtractMethod,
        ExtractVariable,
        RenameSymbol,
        InlineMethod,
        ConvertToAsync,
        OptimizeUsings,
        FormatCode
    }

    public class RefactoringResult
    {
        public string Id { get; set; }
        public bool Success { get; set; }
        public string Error { get; set; }
        public string ModifiedCode { get; set; }
        public List<string> ChangedFiles { get; set; }
    }

    public class RefactoringPreview
    {
        public string Id { get; set; }
        public string OriginalCode { get; set; }
        public string PreviewCode { get; set; }
        public List<CodeChange> Changes { get; set; }
    }

    public class CodeChange
    {
        public int StartLine { get; set; }
        public int EndLine { get; set; }
        public string OriginalText { get; set; }
        public string NewText { get; set; }
        public ChangeType Type { get; set; }
    }

    public enum ChangeType
    {
        Addition,
        Deletion,
        Modification
    }

    public class CodeCleanupSuggestion
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string OriginalCode { get; set; }
        public string CleanedCode { get; set; }
        public CleanupType Type { get; set; }
    }

    public enum CleanupType
    {
        RemoveUnusedUsings,
        FormatCode,
        SimplifyExpressions,
        OptimizeImports,
        AddMissingBraces
    }

    public class CompletionItem
    {
        public string Label { get; set; }
        public string Detail { get; set; }
        public string Documentation { get; set; }
        public string InsertText { get; set; }
        public CompletionItemKind Kind { get; set; }
        public int Priority { get; set; }
        public double Confidence { get; set; }
    }

    public enum CompletionItemKind
    {
        Text,
        Method,
        Function,
        Constructor,
        Field,
        Variable,
        Class,
        Interface,
        Module,
        Property,
        Unit,
        Value,
        Enum,
        Keyword,
        Snippet,
        Color,
        File,
        Reference
    }

    public class CompletionSettings
    {
        public bool Enabled { get; set; }
        public int TriggerCharacterCount { get; set; }
        public int MaxSuggestions { get; set; }
        public double MinConfidence { get; set; }
        public bool IncludeSnippets { get; set; }
        public bool AutoInsert { get; set; }
    }
}