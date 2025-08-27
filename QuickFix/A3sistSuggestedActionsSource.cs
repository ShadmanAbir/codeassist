using Microsoft.VisualStudio.Language.Intellisense;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using A3sist.Services;
using A3sist.Models;

namespace A3sist.QuickFix
{
    [Export(typeof(ISuggestedActionsSourceProvider))]
    [Name("A3sist Suggested Actions")]
    [ContentType("CSharp")]
    [ContentType("Basic")]
    [ContentType("JavaScript")]
    [ContentType("TypeScript")]
    internal class A3sistSuggestedActionsSourceProvider : ISuggestedActionsSourceProvider
    {
        [Import(typeof(ITextStructureNavigatorSelectorService))]
        internal ITextStructureNavigatorSelectorService NavigatorService { get; set; }

        public ISuggestedActionsSource CreateSuggestedActionsSource(ITextView textView, ITextBuffer textBuffer)
        {
            if (textBuffer == null || textView == null)
            {
                return null;
            }

            return new A3sistSuggestedActionsSource(this, textView, textBuffer);
        }
    }

    internal class A3sistSuggestedActionsSource : ISuggestedActionsSource
    {
        private readonly A3sistSuggestedActionsSourceProvider _factory;
        private readonly ITextBuffer _textBuffer;
        private readonly ITextView _textView;

        public A3sistSuggestedActionsSource(A3sistSuggestedActionsSourceProvider factory, ITextView textView, ITextBuffer textBuffer)
        {
            _factory = factory;
            _textView = textView;
            _textBuffer = textBuffer;
        }

        public event EventHandler<EventArgs> SuggestedActionsChanged;

        public void Dispose()
        {
        }

        public IEnumerable<SuggestedActionSet> GetSuggestedActions(ISuggestedActionCategorySet requestedActionCategories, SnapshotSpan range, CancellationToken cancellationToken)
        {
            var actions = new List<ISuggestedAction>();

            try
            {
                // Get A3sist services
                var package = A3sistPackage.Instance;
                if (package == null)
                    return Enumerable.Empty<SuggestedActionSet>();

                var codeAnalysisService = package.GetService<ICodeAnalysisService>();
                var refactoringService = package.GetService<IRefactoringService>();

                if (codeAnalysisService == null || refactoringService == null)
                    return Enumerable.Empty<SuggestedActionSet>();

                // Get current document content
                var snapshot = range.Snapshot;
                var documentText = snapshot.GetText();
                var position = range.Start.Position;

                // Determine language
                var contentType = _textBuffer.ContentType.TypeName;
                var language = MapContentTypeToLanguage(contentType);

                // Get code issues and suggestions asynchronously
                Task.Run(async () =>
                {
                    try
                    {
                        var issues = await codeAnalysisService.AnalyzeCodeAsync(documentText, language);
                        var relevantIssues = issues.Where(issue => IsIssueInRange(issue, range)).ToList();

                        if (relevantIssues.Any())
                        {
                            // Add quick fixes for issues
                            foreach (var issue in relevantIssues)
                            {
                                actions.Add(new A3sistQuickFixAction(issue, _textView, _textBuffer));
                            }

                            // Add AI-powered suggestions
                            var selectedText = range.GetText();
                            if (!string.IsNullOrWhiteSpace(selectedText))
                            {
                                var suggestions = await refactoringService.GetRefactoringSuggestionsAsync(selectedText, language);
                                foreach (var suggestion in suggestions.Take(3)) // Limit to top 3 suggestions
                                {
                                    actions.Add(new A3sistRefactoringAction(suggestion, _textView, _textBuffer, refactoringService));
                                }
                            }

                            // Add general AI assistance
                            actions.Add(new A3sistAIAssistAction(selectedText, _textView, _textBuffer));
                        }

                        // Notify that actions are available
                        if (actions.Any())
                        {
                            SuggestedActionsChanged?.Invoke(this, EventArgs.Empty);
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Error getting A3sist suggestions: {ex.Message}");
                    }
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in GetSuggestedActions: {ex.Message}");
            }

            if (actions.Any())
            {
                return new[] { new SuggestedActionSet(actions) };
            }

            return Enumerable.Empty<SuggestedActionSet>();
        }

        public Task<bool> HasSuggestedActionsAsync(ISuggestedActionCategorySet requestedActionCategories, SnapshotSpan range, CancellationToken cancellationToken)
        {
            return Task.FromResult(true); // Always return true to allow actions to be evaluated
        }

        public bool TryGetTelemetryId(out Guid telemetryId)
        {
            telemetryId = Guid.Empty;
            return false;
        }

        private string MapContentTypeToLanguage(string contentType)
        {
            return contentType.ToLowerInvariant() switch
            {
                "csharp" => "csharp",
                "basic" => "vbnet",
                "javascript" => "javascript",
                "typescript" => "typescript",
                _ => "text"
            };
        }

        private bool IsIssueInRange(CodeIssue issue, SnapshotSpan range)
        {
            // Check if the issue line falls within the range
            var lineNumber = issue.Line - 1; // Convert to 0-based
            var snapshot = range.Snapshot;
            
            if (lineNumber < 0 || lineNumber >= snapshot.LineCount)
                return false;

            var line = snapshot.GetLineFromLineNumber(lineNumber);
            return range.OverlapsWith(line.Extent);
        }
    }

    // Quick fix action for code issues
    internal class A3sistQuickFixAction : ISuggestedAction
    {
        private readonly CodeIssue _issue;
        private readonly ITextView _textView;
        private readonly ITextBuffer _textBuffer;

        public A3sistQuickFixAction(CodeIssue issue, ITextView textView, ITextBuffer textBuffer)
        {
            _issue = issue;
            _textView = textView;
            _textBuffer = textBuffer;
        }

        public string DisplayText => $"A3sist: {_issue.SuggestedFix ?? "Fix this issue"}";

        public string IconAutomationText => "A3sist Quick Fix";

        public System.Windows.Media.ImageSource IconSource => null;

        public string InputGestureText => null;

        public bool HasActionSets => false;

        public Task<IEnumerable<SuggestedActionSet>> GetActionSetsAsync(CancellationToken cancellationToken)
        {
            return Task.FromResult(Enumerable.Empty<SuggestedActionSet>());
        }

        public bool HasPreview => false;

        public Task<object> GetPreviewAsync(CancellationToken cancellationToken)
        {
            return Task.FromResult<object>(null);
        }

        public void Invoke(CancellationToken cancellationToken)
        {
            try
            {
                // Apply the suggested fix
                var snapshot = _textBuffer.CurrentSnapshot;
                var line = snapshot.GetLineFromLineNumber(_issue.Line - 1);
                
                // For demonstration, just highlight the issue or show a message
                Microsoft.VisualStudio.Shell.ThreadHelper.JoinableTaskFactory.Run(async delegate
                {
                    await Microsoft.VisualStudio.Shell.ThreadHelper.JoinableTaskFactory.SwitchToMainThreadAsync();
                    
                    // Show info message with the fix suggestion
                    Microsoft.VisualStudio.Shell.VsShellUtilities.ShowMessageBox(
                        Microsoft.VisualStudio.Shell.ServiceProvider.GlobalProvider,
                        $"A3sist suggests: {_issue.SuggestedFix}\n\nIssue: {_issue.Message}",
                        "A3sist Quick Fix",
                        Microsoft.VisualStudio.Shell.Interop.OLEMSGICON.OLEMSGICON_INFO,
                        Microsoft.VisualStudio.Shell.Interop.OLEMSGBUTTON.OLEMSGBUTTON_OK,
                        Microsoft.VisualStudio.Shell.Interop.OLEMSGDEFBUTTON.OLEMSGDEFBUTTON_FIRST);
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error applying quick fix: {ex.Message}");
            }
        }

        public void Dispose()
        {
        }
    }

    // Refactoring action
    internal class A3sistRefactoringAction : ISuggestedAction
    {
        private readonly RefactoringSuggestion _suggestion;
        private readonly ITextView _textView;
        private readonly ITextBuffer _textBuffer;
        private readonly IRefactoringService _refactoringService;

        public A3sistRefactoringAction(RefactoringSuggestion suggestion, ITextView textView, ITextBuffer textBuffer, IRefactoringService refactoringService)
        {
            _suggestion = suggestion;
            _textView = textView;
            _textBuffer = textBuffer;
            _refactoringService = refactoringService;
        }

        public string DisplayText => $"A3sist: {_suggestion.Title}";

        public string IconAutomationText => "A3sist Refactoring";

        public System.Windows.Media.ImageSource IconSource => null;

        public string InputGestureText => null;

        public bool HasActionSets => false;

        public Task<IEnumerable<SuggestedActionSet>> GetActionSetsAsync(CancellationToken cancellationToken)
        {
            return Task.FromResult(Enumerable.Empty<SuggestedActionSet>());
        }

        public bool HasPreview => true;

        public async Task<object> GetPreviewAsync(CancellationToken cancellationToken)
        {
            try
            {
                var preview = await _refactoringService.PreviewRefactoringAsync(_suggestion);
                if (preview != null)
                {
                    // Return a simple text preview
                    return $"Original:\n{preview.OriginalCode}\n\nRefactored:\n{preview.PreviewCode}";
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error generating preview: {ex.Message}");
            }
            
            return "Preview not available";
        }

        public void Invoke(CancellationToken cancellationToken)
        {
            try
            {
                // Apply the refactoring
                Task.Run(async () =>
                {
                    try
                    {
                        var result = await _refactoringService.ApplyRefactoringAsync(_suggestion);
                        
                        if (result.Success)
                        {
                            // Update the text buffer with the refactored code
                            Microsoft.VisualStudio.Shell.ThreadHelper.JoinableTaskFactory.Run(async delegate
                            {
                                await Microsoft.VisualStudio.Shell.ThreadHelper.JoinableTaskFactory.SwitchToMainThreadAsync();
                                
                                using (var edit = _textBuffer.CreateEdit())
                                {
                                    edit.Replace(0, edit.Snapshot.Length, result.ModifiedCode);
                                    edit.Apply();
                                }
                                
                                // Show success message
                                var statusBar = await Microsoft.VisualStudio.Shell.ServiceProvider.GlobalProvider
                                    .GetServiceAsync(typeof(Microsoft.VisualStudio.Shell.Interop.SVsStatusbar)) 
                                    as Microsoft.VisualStudio.Shell.Interop.IVsStatusbar;
                                statusBar?.SetText($"A3sist: Applied {_suggestion.Title}");
                            });
                        }
                        else
                        {
                            Microsoft.VisualStudio.Shell.ThreadHelper.JoinableTaskFactory.Run(async delegate
                            {
                                await Microsoft.VisualStudio.Shell.ThreadHelper.JoinableTaskFactory.SwitchToMainThreadAsync();
                                
                                Microsoft.VisualStudio.Shell.VsShellUtilities.ShowMessageBox(
                                    Microsoft.VisualStudio.Shell.ServiceProvider.GlobalProvider,
                                    $"Failed to apply refactoring: {result.Error}",
                                    "A3sist Refactoring Error",
                                    Microsoft.VisualStudio.Shell.Interop.OLEMSGICON.OLEMSGICON_CRITICAL,
                                    Microsoft.VisualStudio.Shell.Interop.OLEMSGBUTTON.OLEMSGBUTTON_OK,
                                    Microsoft.VisualStudio.Shell.Interop.OLEMSGDEFBUTTON.OLEMSGDEFBUTTON_FIRST);
                            });
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Error applying refactoring: {ex.Message}");
                    }
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error invoking refactoring action: {ex.Message}");
            }
        }

        public void Dispose()
        {
        }
    }

    // AI assistance action
    internal class A3sistAIAssistAction : ISuggestedAction
    {
        private readonly string _selectedText;
        private readonly ITextView _textView;
        private readonly ITextBuffer _textBuffer;

        public A3sistAIAssistAction(string selectedText, ITextView textView, ITextBuffer textBuffer)
        {
            _selectedText = selectedText;
            _textView = textView;
            _textBuffer = textBuffer;
        }

        public string DisplayText => "A3sist: Ask AI for help with this code";

        public string IconAutomationText => "A3sist AI Assistance";

        public System.Windows.Media.ImageSource IconSource => null;

        public string InputGestureText => null;

        public bool HasActionSets => false;

        public Task<IEnumerable<SuggestedActionSet>> GetActionSetsAsync(CancellationToken cancellationToken)
        {
            return Task.FromResult(Enumerable.Empty<SuggestedActionSet>());
        }

        public bool HasPreview => false;

        public Task<object> GetPreviewAsync(CancellationToken cancellationToken)
        {
            return Task.FromResult<object>(null);
        }

        public void Invoke(CancellationToken cancellationToken)
        {
            try
            {
                // Open chat window with the selected code as context
                Microsoft.VisualStudio.Shell.ThreadHelper.JoinableTaskFactory.Run(async delegate
                {
                    await Microsoft.VisualStudio.Shell.ThreadHelper.JoinableTaskFactory.SwitchToMainThreadAsync();
                    
                    var package = A3sistPackage.Instance;
                    if (package != null)
                    {
                        var chatService = package.GetService<IChatService>();
                        var modelService = package.GetService<IModelManagementService>();
                        var configService = package.GetService<IA3sistConfigurationService>();

                        if (chatService != null && modelService != null && configService != null)
                        {
                            var chatWindow = new A3sist.UI.ChatWindow(chatService, modelService, configService);
                            
                            // Pre-populate with context about the selected code
                            if (!string.IsNullOrWhiteSpace(_selectedText))
                            {
                                chatWindow.MessageTextBox.Text = $"Can you help me understand and improve this code?\n\n```\n{_selectedText}\n```";
                            }
                            
                            chatWindow.Show();
                        }
                    }
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error opening AI assistance: {ex.Message}");
            }
        }

        public void Dispose()
        {
        }
    }
}