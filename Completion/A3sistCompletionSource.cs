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

namespace A3sist.Completion
{
    [Export(typeof(ICompletionSourceProvider))]
    [ContentType("CSharp")]
    [ContentType("Basic")]
    [ContentType("JavaScript")]
    [ContentType("TypeScript")]
    [Name("A3sist Completion")]
    internal class A3sistCompletionSourceProvider : ICompletionSourceProvider
    {
        [Import]
        internal ITextStructureNavigatorSelectorService NavigatorService { get; set; }

        public ICompletionSource TryCreateCompletionSource(ITextBuffer textBuffer)
        {
            return new A3sistCompletionSource(this, textBuffer);
        }
    }

    internal class A3sistCompletionSource : ICompletionSource
    {
        private A3sistCompletionSourceProvider _sourceProvider;
        private ITextBuffer _textBuffer;
        private List<Microsoft.VisualStudio.Language.Intellisense.Completion> _compList;
        private bool _isDisposed = false;

        public A3sistCompletionSource(A3sistCompletionSourceProvider sourceProvider, ITextBuffer textBuffer)
        {
            _sourceProvider = sourceProvider;
            _textBuffer = textBuffer;
        }

        void ICompletionSource.AugmentCompletionSession(ICompletionSession session, IList<CompletionSet> completionSets)
        {
            try
            {
                var snapshot = _textBuffer.CurrentSnapshot;
                var triggerPoint = session.GetTriggerPoint(snapshot);

                if (!triggerPoint.HasValue)
                    return;

                var line = triggerPoint.Value.GetContainingLine();
                var start = triggerPoint.Value;

                // Get word being typed
                var extent = _sourceProvider.NavigatorService.GetTextStructureNavigator(_textBuffer)
                    .GetExtentOfWord(start);
                var applicableTo = snapshot.CreateTrackingSpan(extent.Span, SpanTrackingMode.EdgeInclusive);

                // Get AI completions asynchronously
                Task.Run(async () =>
                {
                    try
                    {
                        var completions = await GetAICompletionsAsync(snapshot, triggerPoint.Value);
                        var completionSet = new CompletionSet(
                            "A3sist",
                            "A3sist AI Completions",
                            applicableTo,
                            completions,
                            null);

                        // Add to completion sets on UI thread
                        Microsoft.VisualStudio.Shell.ThreadHelper.JoinableTaskFactory.Run(async delegate
                        {
                            await Microsoft.VisualStudio.Shell.ThreadHelper.JoinableTaskFactory.SwitchToMainThreadAsync();
                            if (!session.IsDismissed)
                            {
                                completionSets.Add(completionSet);
                                session.Recalculate();
                            }
                        });
                    }
                    catch (Exception ex)
                    {
                        // Log error but don't break completion
                        System.Diagnostics.Debug.WriteLine($"A3sist completion error: {ex.Message}");
                    }
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"A3sist completion session error: {ex.Message}");
            }
        }

        private async Task<IEnumerable<Microsoft.VisualStudio.Language.Intellisense.Completion>> GetAICompletionsAsync(
            ITextSnapshot snapshot, SnapshotPoint triggerPoint)
        {
            try
            {
                // Get the A3sist services
                var package = A3sistPackage.Instance;
                if (package == null)
                    return new List<Microsoft.VisualStudio.Language.Intellisense.Completion>();

                var autoCompleteService = package.GetService<IAutoCompleteService>();
                var codeAnalysisService = package.GetService<ICodeAnalysisService>();

                if (autoCompleteService == null || codeAnalysisService == null)
                    return new List<Microsoft.VisualStudio.Language.Intellisense.Completion>();

                // Check if autocomplete is enabled
                var isEnabled = await autoCompleteService.IsAutoCompleteEnabledAsync();
                if (!isEnabled)
                    return new List<Microsoft.VisualStudio.Language.Intellisense.Completion>();

                // Get document content and cursor position
                var documentText = snapshot.GetText();
                var position = triggerPoint.Position;

                // Determine language from content type
                var contentType = _textBuffer.ContentType.TypeName;
                var language = MapContentTypeToLanguage(contentType);

                // Get AI completions
                var aiCompletions = await autoCompleteService.GetCompletionsAsync(documentText, position, language);

                // Convert to VS completion items
                var completions = new List<Microsoft.VisualStudio.Language.Intellisense.Completion>();

                foreach (var item in aiCompletions.Take(10)) // Limit to 10 suggestions
                {
                    var completion = new Microsoft.VisualStudio.Language.Intellisense.Completion(
                        displayText: item.Label,
                        insertionText: item.InsertText,
                        description: item.Documentation ?? item.Detail,
                        iconSource: GetCompletionIcon(item.Kind),
                        iconAutomationText: item.Kind.ToString());

                    completions.Add(completion);
                }

                return completions;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error getting AI completions: {ex.Message}");
                return new List<Microsoft.VisualStudio.Language.Intellisense.Completion>();
            }
        }

        private string MapContentTypeToLanguage(string contentType)
        {
            return contentType.ToLowerInvariant() switch
            {
                "csharp" => "csharp",
                "basic" => "vbnet",
                "javascript" => "javascript",
                "typescript" => "typescript",
                "python" => "python",
                "cpp" => "cpp",
                "c" => "c",
                _ => "text"
            };
        }

        private System.Windows.Media.ImageSource GetCompletionIcon(CompletionItemKind kind)
        {
            // Return appropriate icons based on completion kind
            // For now, return null - icons can be added later
            return null;
        }

        public void Dispose()
        {
            if (!_isDisposed)
            {
                GC.SuppressFinalize(this);
                _isDisposed = true;
            }
        }
    }

    // Completion command handler for triggering completions
    [Export(typeof(IVsTextViewCreationListener))]
    [ContentType("text")]
    [TextViewRole(PredefinedTextViewRoles.Editable)]
    internal class A3sistCompletionHandlerProvider : IVsTextViewCreationListener
    {
        [Import]
        internal IVsEditorAdaptersFactoryService AdapterService = null;

        [Import]
        internal ICompletionBroker CompletionBroker { get; set; }

        public void VsTextViewCreated(Microsoft.VisualStudio.TextManager.Interop.IVsTextView textViewAdapter)
        {
            ITextView textView = AdapterService.GetWpfTextView(textViewAdapter);
            if (textView == null)
                return;

            Func<A3sistCompletionCommandHandler> createCommandHandler = delegate()
            {
                return new A3sistCompletionCommandHandler(textViewAdapter, textView, this);
            };
            textView.Properties.GetOrCreateSingletonProperty(createCommandHandler);
        }
    }

    internal class A3sistCompletionCommandHandler : Microsoft.VisualStudio.OLE.Interop.IOleCommandTarget
    {
        private Microsoft.VisualStudio.OLE.Interop.IOleCommandTarget _nextCommandHandler;
        private ITextView _textView;
        private A3sistCompletionHandlerProvider _provider;
        private ICompletionSession _session;

        internal A3sistCompletionCommandHandler(Microsoft.VisualStudio.TextManager.Interop.IVsTextView textViewAdapter, 
            ITextView textView, A3sistCompletionHandlerProvider provider)
        {
            this._textView = textView;
            this._provider = provider;

            //add the command to the command chain
            textViewAdapter.AddCommandFilter(this, out _nextCommandHandler);
        }

        public int QueryStatus(ref Guid pguidCmdGroup, uint cCmds, Microsoft.VisualStudio.OLE.Interop.OLECMD[] prgCmds, IntPtr pCmdText)
        {
            return _nextCommandHandler.QueryStatus(ref pguidCmdGroup, cCmds, prgCmds, pCmdText);
        }

        public int Exec(ref Guid pguidCmdGroup, uint nCmdID, uint nCmdexecopt, IntPtr pvaIn, IntPtr pvaOut)
        {
            if (Microsoft.VisualStudio.VSConstants.VsStd2KCmdID.TYPECHAR == (Microsoft.VisualStudio.VSConstants.VsStd2KCmdID)nCmdID)
            {
                // Handle typed character
                var typedChar = (char)(ushort)System.Runtime.InteropServices.Marshal.GetObjectForNativeVariant(pvaIn);
                
                // Let the character be typed first
                int retVal = _nextCommandHandler.Exec(ref pguidCmdGroup, nCmdID, nCmdexecopt, pvaIn, pvaOut);

                // Check if we should trigger completion
                if (ShouldTriggerCompletion(typedChar))
                {
                    TriggerCompletion();
                }
                else if (_session != null && !_session.IsDismissed)
                {
                    // Filter existing session
                    _session.Recalculate();
                }

                return retVal;
            }
            else if (Microsoft.VisualStudio.VSConstants.VsStd2KCmdID.RETURN == (Microsoft.VisualStudio.VSConstants.VsStd2KCmdID)nCmdID ||
                     Microsoft.VisualStudio.VSConstants.VsStd2KCmdID.TAB == (Microsoft.VisualStudio.VSConstants.VsStd2KCmdID)nCmdID)
            {
                // Handle completion commit
                if (_session != null && !_session.IsDismissed)
                {
                    if (_session.SelectedCompletionSet?.SelectionStatus?.IsSelected == true)
                    {
                        _session.Commit();
                        return Microsoft.VisualStudio.VSConstants.S_OK;
                    }
                    else
                    {
                        _session.Dismiss();
                    }
                }
            }
            else if (Microsoft.VisualStudio.VSConstants.VsStd2KCmdID.ESCAPE == (Microsoft.VisualStudio.VSConstants.VsStd2KCmdID)nCmdID)
            {
                // Handle escape
                if (_session != null && !_session.IsDismissed)
                {
                    _session.Dismiss();
                    return Microsoft.VisualStudio.VSConstants.S_OK;
                }
            }

            return _nextCommandHandler.Exec(ref pguidCmdGroup, nCmdID, nCmdexecopt, pvaIn, pvaOut);
        }

        private bool ShouldTriggerCompletion(char typedChar)
        {
            // Trigger completion for common trigger characters
            return char.IsLetter(typedChar) || typedChar == '.' || typedChar == '_' || typedChar == '-';
        }

        private void TriggerCompletion()
        {
            try
            {
                // Dismiss any existing session
                if (_session != null && !_session.IsDismissed)
                    _session.Dismiss();

                // Get caret position
                var caretPoint = _textView.Caret.Position.Point.GetPoint(
                    textBuffer => true, PositionAffinity.Predecessor);

                if (!caretPoint.HasValue)
                    return;

                // Create new completion session
                _session = _provider.CompletionBroker.CreateCompletionSession(
                    _textView,
                    caretPoint.Value.Snapshot.CreateTrackingPoint(caretPoint.Value.Position, PointTrackingMode.Positive),
                    true);

                if (_session != null)
                {
                    _session.Dismissed += OnSessionDismissed;
                    _session.Start();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error triggering A3sist completion: {ex.Message}");
            }
        }

        private void OnSessionDismissed(object sender, EventArgs e)
        {
            if (_session != null)
            {
                _session.Dismissed -= OnSessionDismissed;
                _session = null;
            }
        }
    }
}