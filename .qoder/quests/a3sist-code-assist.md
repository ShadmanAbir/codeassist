# A3sist - AI-Powered Code Assistant Visual Studio Extension

## Overview

A3sist is a comprehensive Visual Studio extension that provides intelligent code assistance through AI-powered features including chat, autocomplete, refactoring, and code suggestions. The extension offers flexible integration with both local and remote Language Learning Models (LLMs) through Model Control Protocol (MCP) and hybrid Retrieval-Augmented Generation (RAG) capabilities. Users can choose between local processing for privacy or remote services for enhanced capabilities. While specialized for C# and .NET development, A3sist supports code detection, fixing, and writing across multiple programming languages.

### Key Features
- **Hybrid AI Integration**: Support for both local LLMs (Ollama, LM Studio) and remote APIs (OpenAI, Anthropic, etc.)
- **Multi-Model Support**: Use multiple local models simultaneously with smart routing and model switching
- **Intelligent Model Selection**: One model at a time with optional multi-model toggle for advanced users
- **Advanced Refactoring Engine**: AI-powered code refactoring with preview and rollback capabilities
- **Code Cleanup Tools**: Automated code formatting, optimization, and best practice enforcement
- **Flexible RAG Options**: Local knowledge bases and/or remote vector databases
- **Intelligent Code Completion**: Context-aware autocomplete functionality
- **Chat Interface**: Interactive AI chat for development assistance with model switching
- **Agent Mode**: Autonomous code analysis and suggestion system
- **IntelliSense Integration**: Bulb-like quick fix and suggestion interface
- **Multi-Language Support**: Primary focus on C#/.NET with extensible language detection
- **Privacy Control**: Users choose between local privacy or remote capabilities
- **Smart Model Routing**: Automatic model selection based on task complexity and user preferences

## Technology Stack & Dependencies

### Core Technologies
- **Framework**: .NET Framework 4.8 / .NET 6+ (for VS 2022 compatibility)
- **UI Framework**: WPF (Windows Presentation Foundation)
- **Extension Framework**: Visual Studio SDK 17.x
- **Language**: C# 10+

### Key Dependencies
```mermaid
graph TD
    A[A3sist Extension] --> B[Visual Studio SDK]
    A --> C[WPF UI Framework]
    A --> D[MCP Client Library]
    A --> E[RAG Engine]
    A --> F[Language Service APIs]
    
    D --> G[Local LLM Interface]
    D --> H[Remote API Clients]
    
    E --> I[Vector Database]
    E --> J[Embedding Models]
    
    F --> K[Roslyn Analyzers]
    F --> L[Language Servers]
```

### External Libraries
- **Microsoft.VisualStudio.SDK**: Extension development framework
- **Microsoft.CodeAnalysis**: Roslyn compiler platform for C# analysis
- **System.Text.Json**: JSON serialization for local and remote communications
- **Microsoft.Extensions.DependencyInjection**: Dependency injection container
- **Microsoft.Extensions.Logging**: Logging framework
- **Local Vector Database**: SQLite with vector extensions or embedded solutions
- **Remote Vector Database Clients**: Pinecone, Qdrant, Weaviate clients
- **Local Embedding Models**: Sentence transformers or similar for text embeddings
- **HTTP Clients**: For remote API communications (OpenAI, Anthropic, etc.)
- **Security Libraries**: For encrypted API key storage

## Architecture

### High-Level Architecture
```mermaid
graph TB
    subgraph "Visual Studio IDE"
        A[A3sist Extension Package]
        B[Command Handlers]
        C[Language Services]
        D[WPF UI Components]
    end
    
    subgraph "Core Engine"
        E[Hybrid MCP Client]
        F[Hybrid RAG Engine]
        G[Code Analysis Engine]
        H[Configuration Manager]
        I[Service Router]
        J[Smart Model Manager]
        K[Refactoring Engine]
        L[Code Cleanup Engine]
    end
    
    subgraph "Local Services"
        J[Local LLM Server]
        K[Local Vector Database]
        L[Local Knowledge Base]
        M[Local Embedding Generator]
    end
    
    subgraph "Remote Services"
        N[Remote LLM APIs]
        O[Remote Vector Databases]
        P[Remote MCP Servers]
        Q[Cloud Knowledge Bases]
    end
    
    A --> B
    A --> C
    A --> D
    B --> E
    C --> G
    D --> H
    I --> J
    I --> N
    E --> I
    F --> K
    F --> O
    F --> L
    F --> Q
    G --> F
```

### Component Architecture

#### 1. Extension Package (A3sistPackage)
- **Purpose**: Main entry point and package registration
- **Responsibilities**:
  - Initialize extension services
  - Register commands and UI components
  - Manage extension lifecycle
  - Handle Visual Studio integration points

#### 2. Command System
```mermaid
classDiagram
    class CommandManager {
        +RegisterCommands()
        +ExecuteCommand(commandId: string)
        +HandleChatCommand()
        +HandleAutoCompleteCommand()
        +HandleRefactorCommand()
    }
    
    class ChatCommand {
        +Execute()
        +ShowChatWindow()
    }
    
    class AutoCompleteCommand {
        +Execute()
        +TriggerCompletion()
    }
    
    class RefactorCommand {
        +Execute()
        +ShowRefactorSuggestions()
    }
    
    CommandManager --> ChatCommand
    CommandManager --> AutoCompleteCommand
    CommandManager --> RefactorCommand
```

#### 3. UI Components (WPF)

##### Chat Interface with Model Selection
```mermaid
classDiagram
    class ChatWindow {
        +ChatHistory: ObservableCollection~ChatMessage~
        +UserInput: string
        +SelectedModel: ModelInfo
        +AvailableModels: ObservableCollection~ModelInfo~
        +SendMessage()
        +ReceiveResponse()
        +ClearHistory()
        +SwitchModel(modelId: string)
        +ShowModelSelector()
    }
    
    class ChatViewModel {
        +Messages: ObservableCollection~ChatMessage~
        +CurrentModel: ModelInfo
        +SendCommand: ICommand
        +ClearCommand: ICommand
        +ModelSwitchCommand: ICommand
        +ConfigureModelsCommand: ICommand
        +HandleUserInput()
        +UpdateModelStatus()
    }
    
    class ChatMessage {
        +Content: string
        +Sender: MessageSender
        +Timestamp: DateTime
        +IsCode: bool
        +ModelUsed: string
        +ProcessingTime: TimeSpan
    }
    
    ChatWindow --> ChatViewModel
    ChatViewModel --> ChatMessage
```

##### Model Configuration Interface
```mermaid
classDiagram
    class ModelConfigurationWindow {
        +LocalModels: ObservableCollection~LocalModelConfig~
        +RemoteModels: ObservableCollection~RemoteModelConfig~
        +SelectedTab: ConfigurationTab
        +TestConnection(modelId: string)
        +SaveConfiguration()
        +AddLocalModel()
        +AddRemoteModel()
        +DeleteModel(modelId: string)
        +ImportModelSettings()
        +ExportModelSettings()
    }
    
    class LocalModelConfig {
        +Id: string
        +Name: string
        +Endpoint: string
        +Port: int
        +ModelName: string
        +IsAvailable: bool
        +MaxTokens: int
        +Temperature: double
        +AutoDetected: bool
    }
    
    class RemoteModelConfig {
        +Id: string
        +Name: string
        +Provider: string
        +Endpoint: string
        +ApiKey: string
        +ModelName: string
        +MaxTokens: int
        +Temperature: double
        +CostPerToken: decimal
        +RateLimit: int
    }
    
    ModelConfigurationWindow --> LocalModelConfig
    ModelConfigurationWindow --> RemoteModelConfig
```

##### MCP Configuration Interface
```mermaid
classDiagram
    class MCPConfigurationWindow {
        +LocalMCPServers: ObservableCollection~LocalMCPConfig~
        +RemoteMCPServers: ObservableCollection~RemoteMCPConfig~
        +SelectedTab: ConfigurationTab
        +TestMCPConnection(serverId: string)
        +SaveConfiguration()
        +AddLocalMCPServer()
        +AddRemoteMCPServer()
        +DeleteMCPServer(serverId: string)
        +DiscoverLocalServers()
        +ValidateServerCapabilities()
    }
    
    class LocalMCPConfig {
        +Id: string
        +Name: string
        +Endpoint: string
        +Port: int
        +Protocol: string
        +IsAvailable: bool
        +SupportedTools: List~string~
        +AutoDetected: bool
        +HealthCheckInterval: int
    }
    
    class RemoteMCPConfig {
        +Id: string
        +Name: string
        +Provider: string
        +Endpoint: string
        +ApiKey: string
        +Protocol: string
        +SupportedTools: List~string~
        +AuthMethod: AuthenticationType
        +RateLimit: int
        +Timeout: int
    }
    
    MCPConfigurationWindow --> LocalMCPConfig
    MCPConfigurationWindow --> RemoteMCPConfig
```

##### RAG Configuration Interface
```mermaid
classDiagram
    class RAGConfigurationWindow {
        +LocalRAGConfigs: ObservableCollection~LocalRAGConfig~
        +RemoteRAGConfigs: ObservableCollection~RemoteRAGConfig~
        +SelectedTab: ConfigurationTab
        +IndexingStatus: IndexingStatusInfo
        +TestRAGConnection(configId: string)
        +SaveConfiguration()
        +ConfigureLocalRAG()
        +ConfigureRemoteRAG()
        +StartIndexing()
        +StopIndexing()
        +ClearIndex()
        +ViewIndexStats()
    }
    
    class LocalRAGConfig {
        +Id: string
        +Name: string
        +VectorStoreType: string
        +DatabasePath: string
        +EmbeddingModel: string
        +EmbeddingDimensions: int
        +IndexedDocuments: int
        +LastIndexed: DateTime
        +AutoIndex: bool
        +SimilarityThreshold: double
    }
    
    class RemoteRAGConfig {
        +Id: string
        +Name: string
        +Provider: string
        +Endpoint: string
        +ApiKey: string
        +IndexName: string
        +EmbeddingModel: string
        +EmbeddingDimensions: int
        +CostPerQuery: decimal
        +CostPerIndex: decimal
        +MonthlyQuota: int
    }
    
    class IndexingStatusInfo {
        +IsIndexing: bool
        +Progress: double
        +CurrentFile: string
        +FilesProcessed: int
        +TotalFiles: int
        +EstimatedTimeRemaining: TimeSpan
        +ErrorCount: int
    }
    
    RAGConfigurationWindow --> LocalRAGConfig
    RAGConfigurationWindow --> RemoteRAGConfig
    RAGConfigurationWindow --> IndexingStatusInfo
```

##### Main Configuration Hub
```mermaid
classDiagram
    class MainConfigurationWindow {
        +ModelConfigTab: ModelConfigurationTab
        +MCPConfigTab: MCPConfigurationTab
        +RAGConfigTab: RAGConfigurationTab
        +GeneralSettingsTab: GeneralSettingsTab
        +SelectedTab: ConfigurationTab
        +OpenModelConfig()
        +OpenMCPConfig()
        +OpenRAGConfig()
        +SaveAllConfigurations()
        +ResetToDefaults()
        +ImportConfiguration()
        +ExportConfiguration()
    }
    
    class GeneralSettingsTab {
        +PreferredMode: ProcessingMode
        +FallbackEnabled: bool
        +PrivacyLevel: PrivacyLevel
        +LogLevel: LogLevel
        +AutoUpdates: bool
        +TelemetryEnabled: bool
        +Theme: ApplicationTheme
        +Language: string
    }
    
    MainConfigurationWindow --> ModelConfigurationWindow
    MainConfigurationWindow --> MCPConfigurationWindow
    MainConfigurationWindow --> RAGConfigurationWindow
    MainConfigurationWindow --> GeneralSettingsTab
```

#### 4. Hybrid MCP Integration Layer

```mermaid
classDiagram
    class HybridMCPClient {
        +ConnectToServer(endpoint: string, type: ServerType)
        +SendRequest(request: MCPRequest)
        +ReceiveResponse(): MCPResponse
        +HandleToolCall(tool: string, params: object)
        +SwitchProvider(providerId: string)
    }
    
    class MCPRequestHandler {
        +HandleCodeCompletion(context: CodeContext)
        +HandleChatRequest(message: string)
        +HandleCodeAnalysis(code: string)
        +RouteRequest(request: MCPRequest)
    }
    
    class ServiceRouter {
        +LocalServers: List~LocalServer~
        +RemoteServers: List~RemoteServer~
        +SelectOptimalServer(preference: UserPreference)
        +LoadBalance()
        +MonitorHealth()
        +FallbackStrategy()
    }
    
    class LocalServerManager {
        +DetectLocalServers(): List~LocalServer~
        +RestartServer(serverId: string)
        +MonitorLocalHealth()
    }
    
    class RemoteServerManager {
        +ValidateApiKeys()
        +TestConnections()
        +ManageRateLimits()
        +HandleAuthFailures()
    }
    
    HybridMCPClient --> MCPRequestHandler
    HybridMCPClient --> ServiceRouter
    ServiceRouter --> LocalServerManager
    ServiceRouter --> RemoteServerManager
```

#### 5. Hybrid RAG Engine

```mermaid
classDiagram
    class HybridRAGEngine {
        +LocalVectorStore: ILocalVectorStore
        +RemoteVectorStore: IRemoteVectorStore
        +LocalEmbeddingModel: ILocalEmbeddingModel
        +RemoteEmbeddingAPI: IRemoteEmbeddingAPI
        +QueryKnowledgeBase(query: string, sources: RAGSources)
        +IndexCodebase(projectPath: string)
        +SearchSimilarCode(codeSnippet: string)
        +SyncLocalRemote()
    }
    
    class KnowledgeIndexer {
        +IndexToLocal(documents: List~Document~)
        +IndexToRemote(documents: List~Document~)
        +UpdateIndex(document: Document, targets: IndexTargets)
        +DeleteFromIndex(documentId: string)
        +BuildHybridIndex(workspacePath: string)
    }
    
    class ContextRetriever {
        +RetrieveFromLocal(query: string)
        +RetrieveFromRemote(query: string)
        +MergeResults(localResults: List, remoteResults: List)
        +RankResults(results: List~SearchResult~)
        +FilterByRelevance(threshold: double)
    }
    
    class RAGSourceManager {
        +LocalSources: List~LocalSource~
        +RemoteSources: List~RemoteSource~
        +UserPreferences: RAGPreferences
        +RouteQuery(query: string)
        +ManageCosts()
    }
    
    HybridRAGEngine --> KnowledgeIndexer
    HybridRAGEngine --> ContextRetriever
    HybridRAGEngine --> RAGSourceManager
```

#### 6. Code Analysis Engine

```mermaid
classDiagram
    class CodeAnalyzer {
        +AnalyzeDocument(document: Document)
        +DetectLanguage(code: string)
        +ExtractContext(position: int)
        +GetSyntaxTree(code: string)
    }
    
    class LanguageDetector {
        +DetectFromExtension(fileName: string)
        +DetectFromContent(code: string)
        +GetSupportedLanguages()
    }
    
    class ContextExtractor {
        +GetSurroundingCode(position: int, range: int)
        +ExtractClassContext(className: string)
        +ExtractMethodContext(methodName: string)
    }
    
    CodeAnalyzer --> LanguageDetector
    CodeAnalyzer --> ContextExtractor
```

#### 7. Smart Model Manager

```mermaid
classDiagram
    class SmartModelManager {
        +ActiveModel: ModelInfo
        +AvailableModels: List~ModelInfo~
        +MultiModelEnabled: bool
        +SwitchModel(modelId: string)
        +RouteRequest(request: AIRequest)
        +GetOptimalModel(taskType: TaskType)
        +MonitorModelPerformance()
        +HandleModelFailover()
    }
    
    class ModelRouter {
        +RouteByTaskType(taskType: TaskType)
        +RouteByComplexity(complexity: ComplexityLevel)
        +RouteByUserPreference()
        +LoadBalanceModels()
        +HandleFallback(failedModel: ModelInfo)
    }
    
    class ModelPerformanceTracker {
        +TrackResponseTime(modelId: string, time: TimeSpan)
        +TrackAccuracy(modelId: string, score: double)
        +TrackResourceUsage(modelId: string, usage: ResourceUsage)
        +GetModelRecommendation(taskType: TaskType)
    }
    
    class TaskClassifier {
        +ClassifyRequest(request: string): TaskType
        +GetComplexityLevel(request: string): ComplexityLevel
        +RequiresSpecializedModel(taskType: TaskType): bool
    }
    
    SmartModelManager --> ModelRouter
    SmartModelManager --> ModelPerformanceTracker
    SmartModelManager --> TaskClassifier
```

#### 8. Advanced Refactoring Engine

```mermaid
classDiagram
    class RefactoringEngine {
        +AnalyzeCode(document: Document)
        +SuggestRefactorings(codeSelection: string)
        +ApplyRefactoring(refactoring: RefactoringAction)
        +PreviewChanges(refactoring: RefactoringAction)
        +RollbackRefactoring(refactoringId: string)
        +ValidateRefactoring(refactoring: RefactoringAction)
    }
    
    class RefactoringAnalyzer {
        +DetectCodeSmells(code: string)
        +IdentifyPatterns(code: string)
        +SuggestOptimizations(code: string)
        +FindDuplicateCode(code: string)
        +AnalyzeComplexity(method: MethodInfo)
    }
    
    class RefactoringAction {
        +Id: string
        +Type: RefactoringType
        +Description: string
        +TargetCode: string
        +ProposedCode: string
        +Confidence: double
        +Impact: ImpactLevel
        +Prerequisites: List~string~
    }
    
    class RefactoringPreview {
        +ShowDiff(original: string, refactored: string)
        +HighlightChanges()
        +ShowImpactAnalysis()
        +AllowUserModification()
        +GenerateReport()
    }
    
    RefactoringEngine --> RefactoringAnalyzer
    RefactoringEngine --> RefactoringAction
    RefactoringEngine --> RefactoringPreview
```

#### 9. Code Cleanup Engine

```mermaid
classDiagram
    class CodeCleanupEngine {
        +CleanupDocument(document: Document)
        +FormatCode(code: string, language: string)
        +OptimizeImports(document: Document)
        +RemoveUnusedCode(document: Document)
        +ApplyBestPractices(code: string)
        +FixCodeStyle(code: string, styleGuide: StyleGuide)
    }
    
    class CleanupRuleEngine {
        +LoadRules(language: string)
        +ApplyRule(rule: CleanupRule, code: string)
        +ValidateRule(rule: CleanupRule)
        +CustomizeRules(userPreferences: RulePreferences)
    }
    
    class CleanupRule {
        +Name: string
        +Description: string
        +Language: string
        +Pattern: string
        +Replacement: string
        +Severity: RuleSeverity
        +Category: RuleCategory
    }
    
    class StyleGuideManager {
        +LoadStyleGuide(name: string)
        +CreateCustomStyleGuide()
        +ApplyStyleGuide(code: string, guide: StyleGuide)
        +ValidateAgainstStyleGuide(code: string)
    }
    
    CodeCleanupEngine --> CleanupRuleEngine
    CodeCleanupEngine --> CleanupRule
    CodeCleanupEngine --> StyleGuideManager
```

## Core Features Architecture

### 1. Chat Mode
**Data Flow:**
```mermaid
sequenceDiagram
    participant User
    participant ChatUI
    participant ServiceRouter
    participant HybridRAGEngine
    participant LocalLLM
    participant RemoteAPI
    
    User->>ChatUI: Type message
    ChatUI->>HybridRAGEngine: Get relevant context
    Note over HybridRAGEngine: Routes to local/remote based on user preference
    HybridRAGEngine-->>ChatUI: Return merged context
    ChatUI->>ServiceRouter: Send enriched prompt
    ServiceRouter->>ServiceRouter: Route based on user preference
    
    alt Local Processing
        ServiceRouter->>LocalLLM: Process request
        LocalLLM-->>ServiceRouter: Return response
    else Remote Processing
        ServiceRouter->>RemoteAPI: Process request
        RemoteAPI-->>ServiceRouter: Return response
    end
    
    ServiceRouter-->>ChatUI: Display response
    ChatUI-->>User: Show in chat window
```

### 2. Agent Mode
**Autonomous Analysis Flow:**
```mermaid
sequenceDiagram
    participant IDE
    participant Agent
    participant CodeAnalyzer
    participant MCPClient
    participant NotificationService
    
    IDE->>Agent: File changed event
    Agent->>CodeAnalyzer: Analyze changes
    CodeAnalyzer-->>Agent: Return analysis
    Agent->>MCPClient: Request suggestions
    MCPClient-->>Agent: Return suggestions
    Agent->>NotificationService: Show suggestions
    NotificationService-->>IDE: Display in bulb/gutter
```

### 3. Autocomplete System
**Completion Flow:**
```mermaid
sequenceDiagram
    participant Editor
    participant CompletionProvider
    participant ContextBuilder
    participant MCPClient
    participant Cache
    
    Editor->>CompletionProvider: Trigger completion
    CompletionProvider->>ContextBuilder: Build context
    ContextBuilder-->>CompletionProvider: Return context
    CompletionProvider->>Cache: Check cache
    alt Cache miss
        CompletionProvider->>MCPClient: Request completions
        MCPClient-->>CompletionProvider: Return completions
        CompletionProvider->>Cache: Store results
    end
    CompletionProvider-->>Editor: Show completion list
```

### 4. Refactoring Mode
**Intelligent Code Refactoring Flow:**
```mermaid
sequenceDiagram
    participant Developer
    participant RefactoringEngine
    participant SmartModelManager
    participant CodeAnalyzer
    participant PreviewWindow
    
    Developer->>RefactoringEngine: Select code for refactoring
    RefactoringEngine->>CodeAnalyzer: Analyze code structure
    CodeAnalyzer-->>RefactoringEngine: Return analysis
    RefactoringEngine->>SmartModelManager: Request refactoring suggestions
    SmartModelManager->>SmartModelManager: Select optimal model for refactoring
    SmartModelManager-->>RefactoringEngine: Return suggestions
    RefactoringEngine->>PreviewWindow: Show refactoring preview
    PreviewWindow-->>Developer: Display diff and impact
    Developer->>RefactoringEngine: Approve/Modify refactoring
    RefactoringEngine->>RefactoringEngine: Apply changes with rollback support
```

### 5. Code Cleanup Mode
**Automated Code Cleanup Flow:**
```mermaid
sequenceDiagram
    participant Developer
    participant CleanupEngine
    participant RuleEngine
    participant StyleGuideManager
    participant Document
    
    Developer->>CleanupEngine: Trigger cleanup (file/project/solution)
    CleanupEngine->>RuleEngine: Load applicable rules
    CleanupEngine->>StyleGuideManager: Get style guide
    CleanupEngine->>Document: Analyze code
    CleanupEngine->>CleanupEngine: Apply cleanup rules
    CleanupEngine->>Developer: Show cleanup summary
    Developer->>CleanupEngine: Confirm changes
    CleanupEngine->>Document: Apply all changes
```

### 6. Smart Model Selection
**Dynamic Model Routing:**
```mermaid
sequenceDiagram
    participant User
    participant SmartModelManager
    participant TaskClassifier
    participant ModelRouter
    participant ActiveModel
    
    User->>SmartModelManager: Send request
    SmartModelManager->>TaskClassifier: Classify task type
    TaskClassifier-->>SmartModelManager: Return task classification
    SmartModelManager->>ModelRouter: Route to optimal model
    
    alt Multi-Model Disabled
        ModelRouter->>ActiveModel: Use single active model
    else Multi-Model Enabled
        ModelRouter->>ModelRouter: Select best model for task
        ModelRouter->>ActiveModel: Switch to optimal model
    end
    
    ActiveModel-->>SmartModelManager: Return response
    SmartModelManager-->>User: Deliver result
```

### 7. Enhanced IntelliSense Integration
**Quick Fix Provider with Refactoring:**
```mermaid
classDiagram
    class A3sistQuickFixProvider {
        +ProvideCodeActions(context: CodeActionContext)
        +GetDiagnostics(document: Document)
        +CreateCodeAction(suggestion: AISuggestion)
        +CreateRefactoringAction(suggestion: RefactoringSuggestion)
        +CreateCleanupAction(suggestion: CleanupSuggestion)
    }
    
    class EnhancedCodeActionProvider {
        +SupportedDiagnostics: List~string~
        +GenerateActions(diagnostic: Diagnostic)
        +GenerateRefactoringActions(codeSelection: string)
        +GenerateCleanupActions(document: Document)
        +ApplyFix(action: CodeAction)
        +PreviewAction(action: CodeAction)
    }
    
    class SuggestionEngine {
        +AnalyzeProblem(diagnostic: Diagnostic)
        +GenerateSuggestions(problem: Problem)
        +GenerateRefactoringSuggestions(code: string)
        +GenerateCleanupSuggestions(code: string)
        +RankSuggestions(suggestions: List~Suggestion~)
        +FilterByConfidence(threshold: double)
    }
    
    A3sistQuickFixProvider --> EnhancedCodeActionProvider
    A3sistQuickFixProvider --> SuggestionEngine
```

### Detailed UI Implementation

#### Chat Window with Model Selection (XAML)
```xml
<Window x:Class="A3sist.UI.Views.ChatWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        Title="A3sist Chat" Height="600" Width="800">
    <Grid>
        <Grid.RowDefinitions>
            <RowDefinition Height="Auto"/>
            <RowDefinition Height="*"/>
            <RowDefinition Height="Auto"/>
            <RowDefinition Height="Auto"/>
        </Grid.RowDefinitions>
        
        <!-- Model Selection Bar -->
        <StackPanel Grid.Row="0" Orientation="Horizontal" Background="#F0F0F0" Padding="10">
            <Label Content="Model:" VerticalAlignment="Center"/>
            <ComboBox x:Name="ModelSelector" Width="200" 
                      ItemsSource="{Binding AvailableModels}"
                      SelectedItem="{Binding SelectedModel}"
                      DisplayMemberPath="DisplayName"/>
            <Label Content="Status:" Margin="20,0,5,0" VerticalAlignment="Center"/>
            <Ellipse Width="10" Height="10" 
                     Fill="{Binding ModelStatus, Converter={StaticResource StatusToColorConverter}}"/>
            <Button Content="Configure" Margin="20,0,0,0" 
                    Command="{Binding ConfigureModelsCommand}"/>
        </StackPanel>
        
        <!-- Chat History -->
        <ScrollViewer Grid.Row="1" x:Name="ChatScrollViewer" 
                      VerticalScrollBarVisibility="Auto">
            <ItemsControl ItemsSource="{Binding Messages}">
                <ItemsControl.ItemTemplate>
                    <DataTemplate>
                        <Border Margin="5" Padding="10" 
                                Background="{Binding Sender, Converter={StaticResource SenderToBackgroundConverter}}"
                                CornerRadius="5">
                            <StackPanel>
                                <StackPanel Orientation="Horizontal" Margin="0,0,0,5">
                                    <Label Content="{Binding Sender}" FontWeight="Bold"/>
                                    <Label Content="{Binding Timestamp, StringFormat='{}{0:HH:mm:ss}'}"/>
                                    <Label Content="{Binding ModelUsed}" FontStyle="Italic" 
                                           Visibility="{Binding IsAIResponse, Converter={StaticResource BoolToVisibilityConverter}}"/>
                                </StackPanel>
                                <TextBlock Text="{Binding Content}" TextWrapping="Wrap"
                                           FontFamily="{Binding IsCode, Converter={StaticResource CodeFontConverter}}"/>
                            </StackPanel>
                        </Border>
                    </DataTemplate>
                </ItemsControl.ItemTemplate>
            </ItemsControl>
        </ScrollViewer>
        
        <!-- Input Area -->
        <Grid Grid.Row="2" Margin="10">
            <Grid.ColumnDefinitions>
                <ColumnDefinition Width="*"/>
                <ColumnDefinition Width="Auto"/>
                <ColumnDefinition Width="Auto"/>
            </Grid.ColumnDefinitions>
            
            <TextBox x:Name="InputTextBox" Grid.Column="0" 
                     Text="{Binding UserInput, UpdateSourceTrigger=PropertyChanged}"
                     AcceptsReturn="True" Height="60" 
                     VerticalScrollBarVisibility="Auto"/>
            <Button Grid.Column="1" Content="Send" Width="80" Height="60"
                    Command="{Binding SendCommand}" Margin="5,0,0,0"/>
            <Button Grid.Column="2" Content="Clear" Width="80" Height="60"
                    Command="{Binding ClearCommand}" Margin="5,0,0,0"/>
        </Grid>
        
        <!-- Status Bar -->
        <StatusBar Grid.Row="3">
            <StatusBarItem Content="{Binding StatusMessage}"/>
            <StatusBarItem HorizontalAlignment="Right" 
                           Content="{Binding ProcessingTime, StringFormat='Last response: {0}ms'}"/>
        </StatusBar>
    </Grid>
</Window>
```

#### Model Configuration Window Implementation
```csharp
public partial class ModelConfigurationWindow : Window
{
    public ModelConfigurationViewModel ViewModel { get; set; }
    
    public ModelConfigurationWindow()
    {
        InitializeComponent();
        ViewModel = new ModelConfigurationViewModel();
        DataContext = ViewModel;
    }
}

public class ModelConfigurationViewModel : ViewModelBase
{
    public ObservableCollection<LocalModelConfig> LocalModels { get; set; }
    public ObservableCollection<RemoteModelConfig> RemoteModels { get; set; }
    public LocalModelConfig SelectedLocalModel { get; set; }
    public RemoteModelConfig SelectedRemoteModel { get; set; }
    
    public ICommand AddLocalModelCommand { get; set; }
    public ICommand AddRemoteModelCommand { get; set; }
    public ICommand TestConnectionCommand { get; set; }
    public ICommand SaveConfigurationCommand { get; set; }
    public ICommand DiscoverModelsCommand { get; set; }
    
    public ModelConfigurationViewModel()
    {
        LocalModels = new ObservableCollection<LocalModelConfig>();
        RemoteModels = new ObservableCollection<RemoteModelConfig>();
        
        InitializeCommands();
        LoadExistingConfiguration();
        DiscoverLocalModels();
    }
    
    private async void DiscoverLocalModels()
    {
        var discoveredModels = await ModelDiscoveryService.DiscoverLocalModelsAsync();
        foreach (var model in discoveredModels)
        {
            LocalModels.Add(model);
        }
    }
    
    private async Task<bool> TestModelConnection(object parameter)
    {
        if (parameter is LocalModelConfig localModel)
        {
            return await TestLocalModelConnection(localModel);
        }
        else if (parameter is RemoteModelConfig remoteModel)
        {
            return await TestRemoteModelConnection(remoteModel);
        }
        return false;
    }
    
    private async Task<bool> TestLocalModelConnection(LocalModelConfig model)
    {
        try
        {
            using var client = new HttpClient();
            client.Timeout = TimeSpan.FromSeconds(5);
            
            var response = await client.GetAsync($"{model.Endpoint}/api/tags");
            model.IsAvailable = response.IsSuccessStatusCode;
            
            if (model.IsAvailable)
            {
                // Get available models from the server
                var content = await response.Content.ReadAsStringAsync();
                var models = JsonSerializer.Deserialize<OllamaModelsResponse>(content);
                model.AvailableModels = models.Models.Select(m => m.Name).ToList();
            }
            
            return model.IsAvailable;
        }
        catch
        {
            model.IsAvailable = false;
            return false;
        }
    }
    
    private async Task<bool> TestRemoteModelConnection(RemoteModelConfig model)
    {
        try
        {
            using var client = new HttpClient();
            client.DefaultRequestHeaders.Authorization = 
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", model.ApiKey);
                
            var testRequest = new
            {
                model = model.ModelName,
                messages = new[] { new { role = "user", content = "test" } },
                max_tokens = 1
            };
            
            var json = JsonSerializer.Serialize(testRequest);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            
            var response = await client.PostAsync($"{model.Endpoint}/v1/chat/completions", content);
            model.IsAvailable = response.IsSuccessStatusCode;
            
            return model.IsAvailable;
        }
        catch
        {
            model.IsAvailable = false;
            return false;
        }
    }
}
```

#### MCP Configuration Window (XAML)
```xml
<Window x:Class="A3sist.UI.Views.MCPConfigurationWindow"
        Title="MCP Configuration" Height="500" Width="700">
    <TabControl>
        <!-- Local MCP Servers Tab -->
        <TabItem Header="Local MCP Servers">
            <Grid>
                <Grid.RowDefinitions>
                    <RowDefinition Height="Auto"/>
                    <RowDefinition Height="*"/>
                    <RowDefinition Height="Auto"/>
                </Grid.RowDefinitions>
                
                <StackPanel Grid.Row="0" Orientation="Horizontal" Margin="10">
                    <Button Content="Discover Servers" Command="{Binding DiscoverLocalServersCommand}"/>
                    <Button Content="Add Server" Command="{Binding AddLocalServerCommand}" Margin="10,0,0,0"/>
                    <Button Content="Test All" Command="{Binding TestAllLocalCommand}" Margin="10,0,0,0"/>
                </StackPanel>
                
                <DataGrid Grid.Row="1" ItemsSource="{Binding LocalMCPServers}" 
                          SelectedItem="{Binding SelectedLocalServer}"
                          AutoGenerateColumns="False" Margin="10">
                    <DataGrid.Columns>
                        <DataGridTextColumn Header="Name" Binding="{Binding Name}" Width="*"/>
                        <DataGridTextColumn Header="Endpoint" Binding="{Binding Endpoint}" Width="2*"/>
                        <DataGridTextColumn Header="Port" Binding="{Binding Port}" Width="Auto"/>
                        <DataGridCheckBoxColumn Header="Available" Binding="{Binding IsAvailable}" Width="Auto"/>
                        <DataGridTemplateColumn Header="Actions" Width="Auto">
                            <DataGridTemplateColumn.CellTemplate>
                                <DataTemplate>
                                    <StackPanel Orientation="Horizontal">
                                        <Button Content="Test" Command="{Binding DataContext.TestServerCommand, RelativeSource={RelativeSource AncestorType=Window}}" 
                                                CommandParameter="{Binding}" Margin="2"/>
                                        <Button Content="Delete" Command="{Binding DataContext.DeleteServerCommand, RelativeSource={RelativeSource AncestorType=Window}}" 
                                                CommandParameter="{Binding}" Margin="2"/>
                                    </StackPanel>
                                </DataTemplate>
                            </DataGridTemplateColumn.CellTemplate>
                        </DataGridTemplateColumn>
                    </DataGrid.Columns>
                </DataGrid>
                
                <GroupBox Grid.Row="2" Header="Server Details" Margin="10">
                    <Grid DataContext="{Binding SelectedLocalServer}">
                        <Grid.ColumnDefinitions>
                            <ColumnDefinition Width="Auto"/>
                            <ColumnDefinition Width="*"/>
                            <ColumnDefinition Width="Auto"/>
                            <ColumnDefinition Width="*"/>
                        </Grid.ColumnDefinitions>
                        <Grid.RowDefinitions>
                            <RowDefinition Height="Auto"/>
                            <RowDefinition Height="Auto"/>
                            <RowDefinition Height="Auto"/>
                        </Grid.RowDefinitions>
                        
                        <Label Grid.Row="0" Grid.Column="0" Content="Name:"/>
                        <TextBox Grid.Row="0" Grid.Column="1" Text="{Binding Name}" Margin="5"/>
                        <Label Grid.Row="0" Grid.Column="2" Content="Endpoint:"/>
                        <TextBox Grid.Row="0" Grid.Column="3" Text="{Binding Endpoint}" Margin="5"/>
                        
                        <Label Grid.Row="1" Grid.Column="0" Content="Port:"/>
                        <TextBox Grid.Row="1" Grid.Column="1" Text="{Binding Port}" Margin="5"/>
                        <Label Grid.Row="1" Grid.Column="2" Content="Protocol:"/>
                        <ComboBox Grid.Row="1" Grid.Column="3" SelectedItem="{Binding Protocol}" Margin="5">
                            <ComboBoxItem Content="HTTP"/>
                            <ComboBoxItem Content="WebSocket"/>
                            <ComboBoxItem Content="gRPC"/>
                        </ComboBox>
                        
                        <Label Grid.Row="2" Grid.Column="0" Content="Supported Tools:"/>
                        <TextBox Grid.Row="2" Grid.Column="1" Grid.ColumnSpan="3" 
                                 Text="{Binding SupportedToolsString}" Margin="5"/>
                    </Grid>
                </GroupBox>
            </Grid>
        </TabItem>
        
        <!-- Remote MCP Servers Tab -->
        <TabItem Header="Remote MCP Servers">
            <Grid>
                <!-- Similar structure for remote servers with API key fields -->
                <Grid.RowDefinitions>
                    <RowDefinition Height="Auto"/>
                    <RowDefinition Height="*"/>
                    <RowDefinition Height="Auto"/>
                </Grid.RowDefinitions>
                
                <StackPanel Grid.Row="0" Orientation="Horizontal" Margin="10">
                    <Button Content="Add Remote Server" Command="{Binding AddRemoteServerCommand}"/>
                    <Button Content="Test All" Command="{Binding TestAllRemoteCommand}" Margin="10,0,0,0"/>
                </StackPanel>
                
                <DataGrid Grid.Row="1" ItemsSource="{Binding RemoteMCPServers}" 
                          SelectedItem="{Binding SelectedRemoteServer}"
                          AutoGenerateColumns="False" Margin="10">
                    <DataGrid.Columns>
                        <DataGridTextColumn Header="Name" Binding="{Binding Name}" Width="*"/>
                        <DataGridTextColumn Header="Provider" Binding="{Binding Provider}" Width="*"/>
                        <DataGridTextColumn Header="Endpoint" Binding="{Binding Endpoint}" Width="2*"/>
                        <DataGridCheckBoxColumn Header="Available" Binding="{Binding IsAvailable}" Width="Auto"/>
                        <DataGridTemplateColumn Header="Actions" Width="Auto">
                            <DataGridTemplateColumn.CellTemplate>
                                <DataTemplate>
                                    <StackPanel Orientation="Horizontal">
                                        <Button Content="Test" Command="{Binding DataContext.TestServerCommand, RelativeSource={RelativeSource AncestorType=Window}}" 
                                                CommandParameter="{Binding}" Margin="2"/>
                                        <Button Content="Delete" Command="{Binding DataContext.DeleteServerCommand, RelativeSource={RelativeSource AncestorType=Window}}" 
                                                CommandParameter="{Binding}" Margin="2"/>
                                    </StackPanel>
                                </DataTemplate>
                            </DataGridTemplateColumn.CellTemplate>
                        </DataGridTemplateColumn>
                    </DataGrid.Columns>
                </DataGrid>
                
                <GroupBox Grid.Row="2" Header="Remote Server Details" Margin="10">
                    <Grid DataContext="{Binding SelectedRemoteServer}">
                        <Grid.ColumnDefinitions>
                            <ColumnDefinition Width="Auto"/>
                            <ColumnDefinition Width="*"/>
                            <ColumnDefinition Width="Auto"/>
                            <ColumnDefinition Width="*"/>
                        </Grid.ColumnDefinitions>
                        <Grid.RowDefinitions>
                            <RowDefinition Height="Auto"/>
                            <RowDefinition Height="Auto"/>
                            <RowDefinition Height="Auto"/>
                        </Grid.RowDefinitions>
                        
                        <Label Grid.Row="0" Grid.Column="0" Content="Name:"/>
                        <TextBox Grid.Row="0" Grid.Column="1" Text="{Binding Name}" Margin="5"/>
                        <Label Grid.Row="0" Grid.Column="2" Content="Provider:"/>
                        <ComboBox Grid.Row="0" Grid.Column="3" SelectedItem="{Binding Provider}" Margin="5">
                            <ComboBoxItem Content="OpenAI"/>
                            <ComboBoxItem Content="Anthropic"/>
                            <ComboBoxItem Content="Custom"/>
                        </ComboBox>
                        
                        <Label Grid.Row="1" Grid.Column="0" Content="Endpoint:"/>
                        <TextBox Grid.Row="1" Grid.Column="1" Text="{Binding Endpoint}" Margin="5"/>
                        <Label Grid.Row="1" Grid.Column="2" Content="API Key:"/>
                        <PasswordBox Grid.Row="1" Grid.Column="3" 
                                     x:Name="ApiKeyBox" Margin="5"/>
                        
                        <Label Grid.Row="2" Grid.Column="0" Content="Rate Limit:"/>
                        <TextBox Grid.Row="2" Grid.Column="1" Text="{Binding RateLimit}" Margin="5"/>
                        <Label Grid.Row="2" Grid.Column="2" Content="Timeout (ms):"/>
                        <TextBox Grid.Row="2" Grid.Column="3" Text="{Binding Timeout}" Margin="5"/>
                    </Grid>
                </GroupBox>
            </Grid>
        </TabItem>
    </TabControl>
</Window>
```

#### RAG Configuration Window (XAML)
```xml
<Window x:Class="A3sist.UI.Views.RAGConfigurationWindow"
        Title="RAG Configuration" Height="600" Width="800">
    <TabControl>
        <!-- Local RAG Tab -->
        <TabItem Header="Local RAG">
            <Grid>
                <Grid.RowDefinitions>
                    <RowDefinition Height="Auto"/>
                    <RowDefinition Height="*"/>
                    <RowDefinition Height="Auto"/>
                    <RowDefinition Height="Auto"/>
                </Grid.RowDefinitions>
                
                <GroupBox Grid.Row="0" Header="Local Vector Store Configuration" Margin="10">
                    <Grid>
                        <Grid.ColumnDefinitions>
                            <ColumnDefinition Width="Auto"/>
                            <ColumnDefinition Width="*"/>
                            <ColumnDefinition Width="Auto"/>
                        </Grid.ColumnDefinitions>
                        <Grid.RowDefinitions>
                            <RowDefinition Height="Auto"/>
                            <RowDefinition Height="Auto"/>
                            <RowDefinition Height="Auto"/>
                            <RowDefinition Height="Auto"/>
                        </Grid.RowDefinitions>
                        
                        <Label Grid.Row="0" Grid.Column="0" Content="Vector Store Type:"/>
                        <ComboBox Grid.Row="0" Grid.Column="1" 
                                  SelectedItem="{Binding LocalRAGConfig.VectorStoreType}" Margin="5">
                            <ComboBoxItem Content="SQLite + Vector Extension"/>
                            <ComboBoxItem Content="Chroma DB"/>
                            <ComboBoxItem Content="FAISS"/>
                        </ComboBox>
                        
                        <Label Grid.Row="1" Grid.Column="0" Content="Database Path:"/>
                        <TextBox Grid.Row="1" Grid.Column="1" 
                                 Text="{Binding LocalRAGConfig.DatabasePath}" Margin="5"/>
                        <Button Grid.Row="1" Grid.Column="2" Content="Browse" 
                                Command="{Binding BrowseDatabasePathCommand}" Margin="5"/>
                        
                        <Label Grid.Row="2" Grid.Column="0" Content="Embedding Model:"/>
                        <ComboBox Grid.Row="2" Grid.Column="1" 
                                  SelectedItem="{Binding LocalRAGConfig.EmbeddingModel}" Margin="5">
                            <ComboBoxItem Content="all-MiniLM-L6-v2"/>
                            <ComboBoxItem Content="all-mpnet-base-v2"/>
                            <ComboBoxItem Content="text-embedding-ada-002 (Local)"/>
                        </ComboBox>
                        
                        <Label Grid.Row="3" Grid.Column="0" Content="Similarity Threshold:"/>
                        <Slider Grid.Row="3" Grid.Column="1" 
                                Value="{Binding LocalRAGConfig.SimilarityThreshold}"
                                Minimum="0" Maximum="1" TickFrequency="0.1" 
                                IsSnapToTickEnabled="True" Margin="5"/>
                    </Grid>
                </GroupBox>
                
                <GroupBox Grid.Row="1" Header="Indexing Status" Margin="10">
                    <Grid>
                        <Grid.RowDefinitions>
                            <RowDefinition Height="Auto"/>
                            <RowDefinition Height="Auto"/>
                            <RowDefinition Height="Auto"/>
                            <RowDefinition Height="*"/>
                        </Grid.RowDefinitions>
                        
                        <StackPanel Grid.Row="0" Orientation="Horizontal" Margin="0,0,0,10">
                            <Button Content="Start Indexing" Command="{Binding StartIndexingCommand}" Margin="0,0,10,0"/>
                            <Button Content="Stop Indexing" Command="{Binding StopIndexingCommand}" Margin="0,0,10,0"/>
                            <Button Content="Clear Index" Command="{Binding ClearIndexCommand}" Margin="0,0,10,0"/>
                        </StackPanel>
                        
                        <ProgressBar Grid.Row="1" Value="{Binding IndexingStatus.Progress}" 
                                     Maximum="100" Height="20" Margin="0,0,0,5"/>
                        
                        <StackPanel Grid.Row="2" Orientation="Horizontal">
                            <Label Content="Status:"/>
                            <Label Content="{Binding IndexingStatus.CurrentStatus}"/>
                            <Label Content="Files Processed:" Margin="20,0,0,0"/>
                            <Label Content="{Binding IndexingStatus.FilesProcessed}"/>
                            <Label Content="/"/>
                            <Label Content="{Binding IndexingStatus.TotalFiles}"/>
                        </StackPanel>
                        
                        <ListBox Grid.Row="3" ItemsSource="{Binding IndexingStatus.RecentFiles}" 
                                 Height="100" Margin="0,5,0,0">
                            <ListBox.ItemTemplate>
                                <DataTemplate>
                                    <StackPanel Orientation="Horizontal">
                                        <TextBlock Text="{Binding FileName}" Width="200"/>
                                        <TextBlock Text="{Binding Status}" Margin="10,0,0,0"/>
                                    </StackPanel>
                                </DataTemplate>
                            </ListBox.ItemTemplate>
                        </ListBox>
                    </Grid>
                </GroupBox>
                
                <GroupBox Grid.Row="2" Header="Index Statistics" Margin="10">
                    <Grid>
                        <Grid.ColumnDefinitions>
                            <ColumnDefinition Width="*"/>
                            <ColumnDefinition Width="*"/>
                            <ColumnDefinition Width="*"/>
                            <ColumnDefinition Width="*"/>
                        </Grid.ColumnDefinitions>
                        
                        <StackPanel Grid.Column="0">
                            <Label Content="Indexed Documents" FontWeight="Bold"/>
                            <Label Content="{Binding LocalRAGConfig.IndexedDocuments}" FontSize="24"/>
                        </StackPanel>
                        
                        <StackPanel Grid.Column="1">
                            <Label Content="Last Indexed" FontWeight="Bold"/>
                            <Label Content="{Binding LocalRAGConfig.LastIndexed, StringFormat='{}{0:yyyy-MM-dd HH:mm}'}"/>
                        </StackPanel>
                        
                        <StackPanel Grid.Column="2">
                            <Label Content="Database Size" FontWeight="Bold"/>
                            <Label Content="{Binding LocalRAGConfig.DatabaseSize}"/>
                        </StackPanel>
                        
                        <StackPanel Grid.Column="3">
                            <Label Content="Embedding Dimensions" FontWeight="Bold"/>
                            <Label Content="{Binding LocalRAGConfig.EmbeddingDimensions}"/>
                        </StackPanel>
                    </Grid>
                </GroupBox>
            </Grid>
        </TabItem>
        
        <!-- Remote RAG Tab -->
        <TabItem Header="Remote RAG">
            <Grid>
                <Grid.RowDefinitions>
                    <RowDefinition Height="Auto"/>
                    <RowDefinition Height="*"/>
                    <RowDefinition Height="Auto"/>
                </Grid.RowDefinitions>
                
                <StackPanel Grid.Row="0" Orientation="Horizontal" Margin="10">
                    <Button Content="Add Remote RAG" Command="{Binding AddRemoteRAGCommand}"/>
                    <Button Content="Test All Connections" Command="{Binding TestAllRemoteCommand}" Margin="10,0,0,0"/>
                </StackPanel>
                
                <DataGrid Grid.Row="1" ItemsSource="{Binding RemoteRAGConfigs}" 
                          SelectedItem="{Binding SelectedRemoteRAG}"
                          AutoGenerateColumns="False" Margin="10">
                    <DataGrid.Columns>
                        <DataGridTextColumn Header="Name" Binding="{Binding Name}" Width="*"/>
                        <DataGridTextColumn Header="Provider" Binding="{Binding Provider}" Width="*"/>
                        <DataGridTextColumn Header="Index Name" Binding="{Binding IndexName}" Width="*"/>
                        <DataGridCheckBoxColumn Header="Connected" Binding="{Binding IsConnected}" Width="Auto"/>
                        <DataGridTextColumn Header="Monthly Queries" Binding="{Binding QueriesThisMonth}" Width="Auto"/>
                        <DataGridTemplateColumn Header="Actions" Width="Auto">
                            <DataGridTemplateColumn.CellTemplate>
                                <DataTemplate>
                                    <StackPanel Orientation="Horizontal">
                                        <Button Content="Test" Command="{Binding DataContext.TestRemoteRAGCommand, RelativeSource={RelativeSource AncestorType=Window}}" 
                                                CommandParameter="{Binding}" Margin="2"/>
                                        <Button Content="Sync" Command="{Binding DataContext.SyncRemoteRAGCommand, RelativeSource={RelativeSource AncestorType=Window}}" 
                                                CommandParameter="{Binding}" Margin="2"/>
                                        <Button Content="Delete" Command="{Binding DataContext.DeleteRemoteRAGCommand, RelativeSource={RelativeSource AncestorType=Window}}" 
                                                CommandParameter="{Binding}" Margin="2"/>
                                    </StackPanel>
                                </DataTemplate>
                            </DataGridTemplateColumn.CellTemplate>
                        </DataGridTemplateColumn>
                    </DataGrid.Columns>
                </DataGrid>
                
                <GroupBox Grid.Row="2" Header="Remote RAG Details" Margin="10">
                    <Grid DataContext="{Binding SelectedRemoteRAG}">
                        <Grid.ColumnDefinitions>
                            <ColumnDefinition Width="Auto"/>
                            <ColumnDefinition Width="*"/>
                            <ColumnDefinition Width="Auto"/>
                            <ColumnDefinition Width="*"/>
                        </Grid.ColumnDefinitions>
                        <Grid.RowDefinitions>
                            <RowDefinition Height="Auto"/>
                            <RowDefinition Height="Auto"/>
                            <RowDefinition Height="Auto"/>
                            <RowDefinition Height="Auto"/>
                        </Grid.RowDefinitions>
                        
                        <Label Grid.Row="0" Grid.Column="0" Content="Name:"/>
                        <TextBox Grid.Row="0" Grid.Column="1" Text="{Binding Name}" Margin="5"/>
                        <Label Grid.Row="0" Grid.Column="2" Content="Provider:"/>
                        <ComboBox Grid.Row="0" Grid.Column="3" SelectedItem="{Binding Provider}" Margin="5">
                            <ComboBoxItem Content="Pinecone"/>
                            <ComboBoxItem Content="Qdrant"/>
                            <ComboBoxItem Content="Weaviate"/>
                            <ComboBoxItem Content="Chroma Cloud"/>
                        </ComboBox>
                        
                        <Label Grid.Row="1" Grid.Column="0" Content="Endpoint:"/>
                        <TextBox Grid.Row="1" Grid.Column="1" Text="{Binding Endpoint}" Margin="5"/>
                        <Label Grid.Row="1" Grid.Column="2" Content="API Key:"/>
                        <PasswordBox Grid.Row="1" Grid.Column="3" 
                                     x:Name="RAGApiKeyBox" Margin="5"/>
                        
                        <Label Grid.Row="2" Grid.Column="0" Content="Index Name:"/>
                        <TextBox Grid.Row="2" Grid.Column="1" Text="{Binding IndexName}" Margin="5"/>
                        <Label Grid.Row="2" Grid.Column="2" Content="Embedding Model:"/>
                        <ComboBox Grid.Row="2" Grid.Column="3" SelectedItem="{Binding EmbeddingModel}" Margin="5">
                            <ComboBoxItem Content="text-embedding-ada-002"/>
                            <ComboBoxItem Content="text-embedding-3-small"/>
                            <ComboBoxItem Content="text-embedding-3-large"/>
                        </ComboBox>
                        
                        <Label Grid.Row="3" Grid.Column="0" Content="Cost Per Query:"/>
                        <TextBox Grid.Row="3" Grid.Column="1" Text="{Binding CostPerQuery}" Margin="5"/>
                        <Label Grid.Row="3" Grid.Column="2" Content="Monthly Quota:"/>
                        <TextBox Grid.Row="3" Grid.Column="3" Text="{Binding MonthlyQuota}" Margin="5"/>
                    </Grid>
                </GroupBox>
            </Grid>
        </TabItem>
        
        <!-- Hybrid Settings Tab -->
        <TabItem Header="Hybrid Settings">
            <GroupBox Header="RAG Routing Configuration" Margin="10">
                <Grid>
                    <Grid.RowDefinitions>
                        <RowDefinition Height="Auto"/>
                        <RowDefinition Height="Auto"/>
                        <RowDefinition Height="Auto"/>
                        <RowDefinition Height="Auto"/>
                        <RowDefinition Height="Auto"/>
                    </Grid.RowDefinitions>
                    
                    <Label Grid.Row="0" Content="Default RAG Mode:" FontWeight="Bold" Margin="0,0,0,10"/>
                    <RadioButton Grid.Row="1" Content="Local Only" IsChecked="{Binding UseLocalOnly}" Margin="20,5,0,5"/>
                    <RadioButton Grid.Row="2" Content="Remote Only" IsChecked="{Binding UseRemoteOnly}" Margin="20,5,0,5"/>
                    <RadioButton Grid.Row="3" Content="Hybrid (Local + Remote)" IsChecked="{Binding UseHybrid}" Margin="20,5,0,5"/>
                    <RadioButton Grid.Row="4" Content="Auto (System Decides)" IsChecked="{Binding UseAuto}" Margin="20,5,0,10"/>
                    
                    <GroupBox Grid.Row="5" Header="Hybrid Configuration" Margin="0,10,0,0">
                        <Grid>
                            <Grid.ColumnDefinitions>
                                <ColumnDefinition Width="Auto"/>
                                <ColumnDefinition Width="*"/>
                            </Grid.ColumnDefinitions>
                            <Grid.RowDefinitions>
                                <RowDefinition Height="Auto"/>
                                <RowDefinition Height="Auto"/>
                                <RowDefinition Height="Auto"/>
                            </Grid.RowDefinitions>
                            
                            <Label Grid.Row="0" Grid.Column="0" Content="Local Weight:"/>
                            <Slider Grid.Row="0" Grid.Column="1" Value="{Binding LocalWeight}" 
                                    Minimum="0" Maximum="1" TickFrequency="0.1" Margin="10,0,0,0"/>
                            
                            <CheckBox Grid.Row="1" Grid.Column="0" Grid.ColumnSpan="2" 
                                      Content="Enable Automatic Sync" IsChecked="{Binding EnableAutoSync}" Margin="0,10,0,0"/>
                            
                            <CheckBox Grid.Row="2" Grid.Column="0" Grid.ColumnSpan="2" 
                                      Content="Fallback to Local on Remote Failure" IsChecked="{Binding EnableFallback}" Margin="0,5,0,0"/>
                        </Grid>
                    </GroupBox>
                </Grid>
            </GroupBox>
        </TabItem>
    </TabControl>
</Window>
```

## Data Models & Configuration

### Configuration Schema
```csharp
public class A3sistConfiguration
{
    public HybridLLMSettings LLMSettings { get; set; }
    public HybridRAGSettings RAGSettings { get; set; }
    public UISettings UISettings { get; set; }
    public FeatureFlags FeatureFlags { get; set; }
    public UserPreferences UserPreferences { get; set; }
}

public class HybridLLMSettings
{
    public List<LocalLLMProvider> LocalProviders { get; set; }
    public List<RemoteLLMProvider> RemoteProviders { get; set; }
    public string DefaultProvider { get; set; }
    public ProviderType PreferredType { get; set; } // Local, Remote, or Auto
    public Dictionary<string, string> ApiKeys { get; set; }
    public int TimeoutSeconds { get; set; }
    public int MaxTokens { get; set; }
    public bool AutoDetectLocalServers { get; set; }
    public bool EnableFallback { get; set; }
}

public class HybridRAGSettings
{
    public LocalRAGConfig LocalConfig { get; set; }
    public RemoteRAGConfig RemoteConfig { get; set; }
    public RAGMode Mode { get; set; } // Local, Remote, Hybrid
    public bool AutoIndexWorkspace { get; set; }
    public double SimilarityThreshold { get; set; }
    public int MaxContextLength { get; set; }
    public bool SyncLocalRemote { get; set; }
}

public class LocalRAGConfig
{
    public string VectorStoreType { get; set; }
    public string EmbeddingModel { get; set; }
    public string IndexPath { get; set; }
}

public class RemoteRAGConfig
{
    public string VectorDatabaseProvider { get; set; } // Pinecone, Qdrant, etc.
    public string EmbeddingAPIProvider { get; set; } // OpenAI, Cohere, etc.
    public string ConnectionString { get; set; }
    public Dictionary<string, string> ApiKeys { get; set; }
}

public class UserPreferences
{
    public bool PreferLocalProcessing { get; set; }
    public bool AllowRemoteFallback { get; set; }
    public bool ShareCodeWithRemote { get; set; }
    public CostLimits CostLimits { get; set; }
    public PrivacyLevel PrivacyLevel { get; set; }
}

public class FeatureFlags
{
    public bool EnableChat { get; set; }
    public bool EnableAutoComplete { get; set; }
    public bool EnableAgent { get; set; }
    public bool EnableRefactoring { get; set; }
    public bool EnableCodeCleanup { get; set; }
    public bool EnableMultiLanguage { get; set; }
    public bool EnableLocalRAG { get; set; }
    public bool EnableRemoteRAG { get; set; }
    public bool EnableHybridMode { get; set; }
    public bool EnableMultiModelSupport { get; set; }
    public bool EnableSmartModelRouting { get; set; }
    public bool EnableRefactoringPreview { get; set; }
    public bool EnableAutomaticCleanup { get; set; }
}

public class SmartModelSettings
{
    public bool MultiModelEnabled { get; set; }
    public string DefaultModelId { get; set; }
    public ModelSelectionStrategy SelectionStrategy { get; set; }
    public Dictionary<TaskType, string> TaskSpecificModels { get; set; }
    public bool EnablePerformanceTracking { get; set; }
    public bool EnableAutomaticFallback { get; set; }
    public int ModelSwitchDelayMs { get; set; }
}

public class RefactoringSettings
{
    public bool EnablePreviewMode { get; set; }
    public bool RequireConfirmation { get; set; }
    public double MinConfidenceThreshold { get; set; }
    public bool EnableRollback { get; set; }
    public int MaxRollbackHistory { get; set; }
    public List<RefactoringType> EnabledRefactorings { get; set; }
}

public class CleanupSettings
{
    public bool EnableOnSave { get; set; }
    public bool EnableOnBuild { get; set; }
    public string StyleGuideName { get; set; }
    public List<CleanupRule> CustomRules { get; set; }
    public CleanupScope DefaultScope { get; set; }
    public bool ShowCleanupSummary { get; set; }
}
```

### Message Models
```csharp
public class ChatMessage
{
    public string Id { get; set; }
    public string Content { get; set; }
    public MessageRole Role { get; set; }
    public DateTime Timestamp { get; set; }
    public List<CodeSnippet> CodeSnippets { get; set; }
    public Dictionary<string, object> Metadata { get; set; }
}

public class CompletionRequest
{
    public string Code { get; set; }
    public int Position { get; set; }
    public string Language { get; set; }
    public CodeContext Context { get; set; }
    public CompletionSettings Settings { get; set; }
}

public class CodeContext
{
    public string FileName { get; set; }
    public string ProjectName { get; set; }
    public List<string> ImportedNamespaces { get; set; }
    public List<MethodSignature> AvailableMethods { get; set; }
    public List<PropertyInfo> AvailableProperties { get; set; }
}
```

## Implementation Details

### Project Structure
```
A3sist.Extension/
├── A3sist.Core/                    # Core business logic
│   ├── MCP/                        # MCP client implementation
│   ├── RAG/                        # RAG engine
│   ├── AI/                         # AI service abstractions
│   ├── CodeAnalysis/               # Code analysis utilities
│   └── Models/                     # Data models
├── A3sist.UI/                      # WPF UI components
│   ├── Views/                      # WPF windows and user controls
│   ├── ViewModels/                 # MVVM view models
│   ├── Converters/                 # Value converters
│   └── Resources/                  # Styles, templates, icons
├── A3sist.VSPackage/               # Visual Studio integration
│   ├── Commands/                   # VS command handlers
│   ├── Services/                   # VS service implementations
│   ├── Providers/                  # Language service providers
│   └── Extensions/                 # Extension methods
├── A3sist.Configuration/           # Configuration management
└── A3sist.Common/                  # Shared utilities
```

### Key Implementation Classes

#### Extension Package Entry Point
```csharp
[PackageRegistration(UseManagedResourcesOnly = true, AllowsBackgroundLoading = true)]
[InstalledProductRegistration("A3sist", "AI-Powered Code Assistant", "1.0")]
[Guid(PackageGuidString)]
[ProvideMenuResource("Menus.ctmenu", 1)]
[ProvideToolWindow(typeof(ChatToolWindow))]
public sealed class A3sistPackage : AsyncPackage
{
    public const string PackageGuidString = "12345678-1234-1234-1234-123456789012";
    
    protected override async Task InitializeAsync(CancellationToken cancellationToken, IProgress<ServiceCreationCallback> progress)
    {
        await this.JoinableTaskFactory.SwitchToMainThreadAsync(cancellationToken);
        
        // Initialize services
        var serviceContainer = new ServiceContainer();
        RegisterServices(serviceContainer);
        
        // Register commands
        await ChatCommand.InitializeAsync(this);
        await AutoCompleteCommand.InitializeAsync(this);
        await SettingsCommand.InitializeAsync(this);
    }
}
```

#### Hybrid MCP Client Implementation
```csharp
public interface IHybridMCPClient
{
    Task<MCPResponse> SendRequestAsync(MCPRequest request);
    Task<bool> ConnectToLocalServerAsync(string endpoint);
    Task<bool> ConnectToRemoteServerAsync(string endpoint, string apiKey);
    void Disconnect();
    Task<List<LocalServer>> DiscoverLocalServersAsync();
    Task<List<RemoteServer>> GetConfiguredRemoteServersAsync();
    event EventHandler<MCPResponseEventArgs> ResponseReceived;
}

public class HybridMCPClient : IHybridMCPClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<HybridMCPClient> _logger;
    private readonly ServiceRouter _serviceRouter;
    private readonly UserPreferences _userPreferences;
    
    public async Task<MCPResponse> SendRequestAsync(MCPRequest request)
    {
        var selectedServer = await _serviceRouter.SelectOptimalServerAsync(request, _userPreferences);
        
        if (selectedServer.Type == ServerType.Local)
        {
            return await SendToLocalServerAsync(request, selectedServer);
        }
        else
        {
            return await SendToRemoteServerAsync(request, selectedServer);
        }
    }
    
    private async Task<MCPResponse> SendToLocalServerAsync(MCPRequest request, ServerInfo server)
    {
        var json = JsonSerializer.Serialize(request);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        
        var response = await _httpClient.PostAsync($"{server.Endpoint}/mcp", content);
        var responseJson = await response.Content.ReadAsStringAsync();
        
        return JsonSerializer.Deserialize<MCPResponse>(responseJson);
    }
    
    private async Task<MCPResponse> SendToRemoteServerAsync(MCPRequest request, ServerInfo server)
    {
        _httpClient.DefaultRequestHeaders.Authorization = 
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", server.ApiKey);
            
        var json = JsonSerializer.Serialize(request);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        
        var response = await _httpClient.PostAsync($"{server.Endpoint}/v1/chat/completions", content);
        var responseJson = await response.Content.ReadAsStringAsync();
        
        // Convert from OpenAI format to MCP format
        return ConvertToMCPResponse(responseJson);
    }
    
    public async Task<List<LocalServer>> DiscoverLocalServersAsync()
    {
        var servers = new List<LocalServer>();
        
        // Check common local LLM server ports
        var commonPorts = new[] 
        { 
            (11434, "Ollama"), 
            (1234, "LM Studio"), 
            (5000, "Text Generation WebUI"),
            (8080, "LocalAI")
        };
        
        foreach (var (port, name) in commonPorts)
        {
            try
            {
                var endpoint = $"http://localhost:{port}";
                var response = await _httpClient.GetAsync($"{endpoint}/api/tags", 
                    new CancellationToken(TimeSpan.FromSeconds(2)));
                    
                if (response.IsSuccessStatusCode)
                {
                    servers.Add(new LocalServer 
                    { 
                        Name = name,
                        Endpoint = endpoint, 
                        Port = port, 
                        IsAvailable = true 
                    });
                }
            }
            catch
            {
                // Server not available on this port
            }
        }
        
        return servers;
    }
    
    public async Task<List<RemoteServer>> GetConfiguredRemoteServersAsync()
    {
        var config = await LoadConfigurationAsync();
        return config.LLMSettings.RemoteProviders
            .Where(p => !string.IsNullOrEmpty(p.ApiKey))
            .Select(p => new RemoteServer
            {
                Name = p.Name,
                Endpoint = p.Endpoint,
                ApiKey = p.ApiKey,
                Provider = p.Provider,
                IsAvailable = true // Will be validated separately
            }).ToList();
    }
}
```

#### Hybrid RAG Engine Core
```csharp
public interface IHybridRAGEngine
{
    Task<List<RelevantContext>> SearchAsync(string query, int maxResults = 5, RAGSources sources = RAGSources.Auto);
    Task IndexDocumentAsync(Document document, IndexTargets targets = IndexTargets.Auto);
    Task IndexWorkspaceAsync(string workspacePath);
    Task InitializeAsync();
    Task SyncLocalRemoteAsync();
}

public class HybridRAGEngine : IHybridRAGEngine
{
    private readonly ILocalVectorStore _localVectorStore;
    private readonly IRemoteVectorStore _remoteVectorStore;
    private readonly ILocalEmbeddingGenerator _localEmbeddingGenerator;
    private readonly IRemoteEmbeddingAPI _remoteEmbeddingAPI;
    private readonly RAGSourceManager _sourceManager;
    private readonly ILogger<HybridRAGEngine> _logger;
    
    public async Task<List<RelevantContext>> SearchAsync(string query, int maxResults = 5, RAGSources sources = RAGSources.Auto)
    {
        var results = new List<RelevantContext>();
        
        if (sources == RAGSources.Auto)
        {
            sources = _sourceManager.DetermineOptimalSources(query);
        }
        
        // Search local sources
        if (sources.HasFlag(RAGSources.Local) && _localVectorStore != null)
        {
            var localEmbedding = await _localEmbeddingGenerator.GenerateEmbeddingAsync(query);
            var localResults = await _localVectorStore.SearchSimilarAsync(localEmbedding, maxResults / 2);
            
            results.AddRange(localResults.Select(item => new RelevantContext
            {
                Content = item.Content,
                Similarity = item.Score,
                Source = "Local: " + item.Metadata["source"].ToString(),
                FilePath = item.Metadata["filePath"].ToString(),
                SourceType = ContextSourceType.Local
            }));
        }
        
        // Search remote sources
        if (sources.HasFlag(RAGSources.Remote) && _remoteVectorStore != null)
        {
            try
            {
                var remoteEmbedding = await _remoteEmbeddingAPI.GenerateEmbeddingAsync(query);
                var remoteResults = await _remoteVectorStore.SearchSimilarAsync(remoteEmbedding, maxResults / 2);
                
                results.AddRange(remoteResults.Select(item => new RelevantContext
                {
                    Content = item.Content,
                    Similarity = item.Score,
                    Source = "Remote: " + item.Metadata["source"].ToString(),
                    SourceType = ContextSourceType.Remote
                }));
            }
            catch (Exception ex)
            {
                _logger.LogWarning($"Remote RAG search failed: {ex.Message}");
                // Fall back to local only if remote fails
            }
        }
        
        // Merge and rank results
        return results
            .OrderByDescending(r => r.Similarity)
            .Take(maxResults)
            .ToList();
    }
    
    public async Task IndexDocumentAsync(Document document, IndexTargets targets = IndexTargets.Auto)
    {
        if (targets == IndexTargets.Auto)
        {
            targets = _sourceManager.DetermineOptimalTargets(document);
        }
        
        // Index to local storage
        if (targets.HasFlag(IndexTargets.Local))
        {
            var localEmbedding = await _localEmbeddingGenerator.GenerateEmbeddingAsync(document.Content);
            await _localVectorStore.IndexAsync(document, localEmbedding);
        }
        
        // Index to remote storage (if user allows and has configured)
        if (targets.HasFlag(IndexTargets.Remote) && _sourceManager.AllowRemoteIndexing(document))
        {
            try
            {
                var remoteEmbedding = await _remoteEmbeddingAPI.GenerateEmbeddingAsync(document.Content);
                await _remoteVectorStore.IndexAsync(document, remoteEmbedding);
            }
            catch (Exception ex)
            {
                _logger.LogWarning($"Remote indexing failed: {ex.Message}");
                // Continue with local indexing
            }
        }
    }
    
    public async Task InitializeAsync()
    {
        // Initialize local components
        if (_localEmbeddingGenerator != null)
        {
            await _localEmbeddingGenerator.LoadModelAsync();
        }
        
        if (_localVectorStore != null)
        {
            await _localVectorStore.InitializeAsync();
        }
        
        // Test remote connections if configured
        if (_remoteVectorStore != null)
        {
            try
            {
                await _remoteVectorStore.TestConnectionAsync();
            }
            catch (Exception ex)
            {
                _logger.LogWarning($"Remote vector store connection failed: {ex.Message}");
            }
        }
        
        _logger.LogInformation("Hybrid RAG engine initialized successfully");
    }
    
    public async Task IndexWorkspaceAsync(string workspacePath)
    {
        var codeFiles = Directory.GetFiles(workspacePath, "*.cs", SearchOption.AllDirectories)
            .Concat(Directory.GetFiles(workspacePath, "*.js", SearchOption.AllDirectories))
            .Concat(Directory.GetFiles(workspacePath, "*.ts", SearchOption.AllDirectories))
            .Concat(Directory.GetFiles(workspacePath, "*.py", SearchOption.AllDirectories));
            
        foreach (var filePath in codeFiles)
        {
            var content = await File.ReadAllTextAsync(filePath);
            var document = new Document
            {
                Content = content,
                FilePath = filePath,
                Language = DetectLanguage(filePath),
                IsCode = true
            };
            
            // Only index to local for code files by default (privacy)
            var targets = _sourceManager.UserAllowsRemoteCodeIndexing() 
                ? IndexTargets.Both 
                : IndexTargets.Local;
                
            await IndexDocumentAsync(document, targets);
        }
    }
}
```

#### Smart Model Manager Implementation
```csharp
public interface ISmartModelManager
{
    Task<ModelResponse> ProcessRequestAsync(AIRequest request);
    Task SwitchModelAsync(string modelId);
    Task<List<ModelInfo>> GetAvailableModelsAsync();
    bool IsMultiModelEnabled { get; }
    void EnableMultiModelSupport(bool enable);
    event EventHandler<ModelSwitchEventArgs> ModelSwitched;
}

public class SmartModelManager : ISmartModelManager
{
    private readonly IModelRouter _modelRouter;
    private readonly ITaskClassifier _taskClassifier;
    private readonly IModelPerformanceTracker _performanceTracker;
    private ModelInfo _activeModel;
    private readonly SmartModelSettings _settings;
    
    public bool IsMultiModelEnabled => _settings.MultiModelEnabled;
    
    public async Task<ModelResponse> ProcessRequestAsync(AIRequest request)
    {
        var taskType = _taskClassifier.ClassifyRequest(request.Content);
        var complexity = _taskClassifier.GetComplexityLevel(request.Content);
        
        ModelInfo targetModel;
        
        if (_settings.MultiModelEnabled)
        {
            // Route to optimal model based on task
            targetModel = await _modelRouter.SelectOptimalModelAsync(taskType, complexity);
            
            if (targetModel.Id != _activeModel?.Id)
            {
                await SwitchModelAsync(targetModel.Id);
            }
        }
        else
        {
            // Use single active model
            targetModel = _activeModel;
        }
        
        try
        {
            var startTime = DateTime.Now;
            var response = await targetModel.ProcessAsync(request);
            var duration = DateTime.Now - startTime;
            
            // Track performance
            _performanceTracker.TrackResponseTime(targetModel.Id, duration);
            _performanceTracker.TrackAccuracy(targetModel.Id, EvaluateResponse(response));
            
            return response;
        }
        catch (Exception ex)
        {
            // Handle fallback if enabled
            if (_settings.EnableAutomaticFallback)
            {
                var fallbackModel = await _modelRouter.GetFallbackModelAsync(targetModel);
                if (fallbackModel != null)
                {
                    return await fallbackModel.ProcessAsync(request);
                }
            }
            throw;
        }
    }
    
    public async Task SwitchModelAsync(string modelId)
    {
        var newModel = await GetModelByIdAsync(modelId);
        if (newModel != null && newModel.IsAvailable)
        {
            var previousModel = _activeModel;
            _activeModel = newModel;
            
            // Add delay if configured to prevent rapid switching
            if (_settings.ModelSwitchDelayMs > 0)
            {
                await Task.Delay(_settings.ModelSwitchDelayMs);
            }
            
            ModelSwitched?.Invoke(this, new ModelSwitchEventArgs
            {
                PreviousModel = previousModel,
                NewModel = newModel,
                Timestamp = DateTime.Now
            });
        }
    }
}

public class TaskClassifier
{
    public TaskType ClassifyRequest(string request)
    {
        // Simple classification logic - can be enhanced with ML
        if (ContainsRefactoringKeywords(request))
            return TaskType.Refactoring;
            
        if (ContainsCompletionPatterns(request))
            return TaskType.CodeCompletion;
            
        if (ContainsExplanationKeywords(request))
            return TaskType.Explanation;
            
        if (ContainsDebuggingKeywords(request))
            return TaskType.Debugging;
            
        return TaskType.General;
    }
    
    public ComplexityLevel GetComplexityLevel(string request)
    {
        var wordCount = request.Split(' ').Length;
        var hasCodeBlocks = request.Contains("```");
        var hasMultipleQuestions = request.Count(c => c == '?') > 1;
        
        if (wordCount > 100 || hasCodeBlocks || hasMultipleQuestions)
            return ComplexityLevel.High;
        else if (wordCount > 30)
            return ComplexityLevel.Medium;
        else
            return ComplexityLevel.Low;
    }
}
```

#### Enhanced Refactoring Engine Implementation
```csharp
public interface IRefactoringEngine
{
    Task<List<RefactoringAction>> AnalyzeCodeAsync(Document document);
    Task<List<RefactoringAction>> SuggestRefactoringsAsync(string codeSelection);
    Task<RefactoringResult> ApplyRefactoringAsync(RefactoringAction refactoring);
    Task<RefactoringPreview> PreviewChangesAsync(RefactoringAction refactoring);
    Task<bool> RollbackRefactoringAsync(string refactoringId);
}

public class RefactoringEngine : IRefactoringEngine
{
    private readonly ISmartModelManager _modelManager;
    private readonly IRefactoringAnalyzer _analyzer;
    private readonly ICodeAnalyzer _codeAnalyzer;
    private readonly List<RefactoringHistory> _history;
    
    public async Task<List<RefactoringAction>> SuggestRefactoringsAsync(string codeSelection)
    {
        // Analyze code structure
        var codeContext = _codeAnalyzer.ExtractContext(codeSelection);
        var codeSmells = _analyzer.DetectCodeSmells(codeSelection);
        
        // Build refactoring request
        var request = new AIRequest
        {
            Content = BuildRefactoringPrompt(codeSelection, codeContext, codeSmells),
            TaskType = TaskType.Refactoring,
            Context = codeContext
        };
        
        // Get AI suggestions
        var response = await _modelManager.ProcessRequestAsync(request);
        
        // Parse and validate suggestions
        var refactorings = ParseRefactoringSuggestions(response.Content);
        
        // Filter by confidence and validate
        return refactorings
            .Where(r => r.Confidence >= 0.7) // Configurable threshold
            .Where(r => ValidateRefactoring(r))
            .ToList();
    }
    
    public async Task<RefactoringPreview> PreviewChangesAsync(RefactoringAction refactoring)
    {
        return new RefactoringPreview
        {
            OriginalCode = refactoring.TargetCode,
            RefactoredCode = refactoring.ProposedCode,
            Changes = GenerateDiff(refactoring.TargetCode, refactoring.ProposedCode),
            ImpactAnalysis = AnalyzeImpact(refactoring),
            Warnings = ValidateRefactoring(refactoring)
        };
    }
    
    public async Task<RefactoringResult> ApplyRefactoringAsync(RefactoringAction refactoring)
    {
        try
        {
            // Store in history for rollback
            var historyEntry = new RefactoringHistory
            {
                Id = Guid.NewGuid().ToString(),
                Action = refactoring,
                AppliedAt = DateTime.Now,
                OriginalCode = refactoring.TargetCode
            };
            _history.Add(historyEntry);
            
            // Apply the refactoring
            var result = await ApplyCodeChanges(refactoring);
            
            return new RefactoringResult
            {
                Success = result.Success,
                RefactoringId = historyEntry.Id,
                ChangesApplied = result.ChangesApplied,
                Errors = result.Errors
            };
        }
        catch (Exception ex)
        {
            return new RefactoringResult
            {
                Success = false,
                Errors = new[] { ex.Message }
            };
        }
    }
}

## Development Phases

### Phase 1: Core MVP (Weeks 1-6)
**Focus**: Essential functionality without advanced features

#### Sprint 1: Foundation (Week 1-2)
- [ ] Set up Visual Studio extension project structure
- [ ] Implement basic package registration and initialization
- [ ] Create simple WPF chat window (basic UI only)
- [ ] Basic MCP client for local LLM communication (no error handling)
- [ ] Minimal configuration system for LLM endpoints
- [ ] Simple model switching (one model at a time)

#### Sprint 2: Core Chat Functionality (Week 3-4)
- [ ] Complete chat UI with message history
- [ ] Implement basic chat message handling and display
- [ ] Basic code snippet detection (no syntax highlighting)
- [ ] Simple settings window for LLM configuration
- [ ] Basic local model auto-discovery

#### Sprint 3: Basic Code Integration (Week 5-6)
- [ ] Document context extraction (minimal)
- [ ] Simple autocomplete provider registration
- [ ] Basic code analysis for C# files only
- [ ] Command registration and menu integration
- [ ] Basic IntelliSense bulb integration

### Phase 2: Essential Features (Weeks 7-12)
**Focus**: Core AI features without optimization

#### Sprint 4: Model Management (Week 7-8)
- [ ] Smart Model Manager implementation
- [ ] Basic task classification (simple rules)
- [ ] Model switching capabilities
- [ ] Multi-model toggle in settings (defer performance tracking)

#### Sprint 5: RAG Integration (Week 9-10)
- [ ] Local RAG engine (basic implementation)
- [ ] Simple workspace indexing
- [ ] Basic context retrieval for chat
- [ ] Simple vector storage (SQLite only)

#### Sprint 6: Configuration UI (Week 11-12)
- [ ] Model configuration window
- [ ] MCP configuration window
- [ ] RAG configuration window
- [ ] Basic connection testing (no retry logic)

### Phase 3: Advanced Features (Weeks 13-18)
**Focus**: Refactoring, cleanup, and multi-language support

#### Sprint 7: Refactoring Engine (Week 13-14)
- [ ] Basic refactoring suggestion engine
- [ ] Simple code transformation utilities
- [ ] Basic preview system (no rollback yet)
- [ ] Integration with code actions

#### Sprint 8: Code Cleanup (Week 15-16)
- [ ] Basic code cleanup engine
- [ ] Simple formatting rules
- [ ] Style guide integration (basic)
- [ ] Cleanup on-demand only

#### Sprint 9: Multi-Language Support (Week 17-18)
- [ ] Language detection enhancement
- [ ] Basic support for JavaScript/TypeScript
- [ ] Basic support for Python
- [ ] Simple language-specific rules

### Phase 4: Quality & Performance (Weeks 19-24)
**Focus**: Logging, testing, caching, and optimization

#### Sprint 10: Logging Infrastructure (Week 19-20)
- [ ] Comprehensive logging framework implementation
- [ ] Error tracking and reporting
- [ ] Performance monitoring
- [ ] Debug logging for troubleshooting
- [ ] Log file management and rotation

#### Sprint 11: Caching System (Week 21-22)
- [ ] Response caching for autocomplete
- [ ] Model response caching
- [ ] Context caching for RAG
- [ ] Cache invalidation strategies
- [ ] Memory management for caches

#### Sprint 12: Testing Framework (Week 23-24)
- [ ] Unit testing infrastructure
- [ ] Integration testing for core features
- [ ] Mock services for testing
- [ ] Performance testing
- [ ] UI testing setup

### Phase 5: Polish & Optimization (Weeks 25-30)
**Focus**: Advanced features and production readiness

#### Sprint 13: Advanced Error Handling (Week 25-26)
- [ ] Comprehensive error handling
- [ ] Retry mechanisms
- [ ] Fallback strategies
- [ ] User-friendly error messages
- [ ] Recovery procedures

#### Sprint 14: Performance Optimization (Week 27-28)
- [ ] Response time optimization
- [ ] Memory usage optimization
- [ ] Background processing optimization
- [ ] Model performance tracking
- [ ] Resource usage monitoring

#### Sprint 15: Advanced Features (Week 29-30)
- [ ] Rollback system for refactoring
- [ ] Advanced caching strategies
- [ ] Syntax highlighting for code snippets
- [ ] Advanced cleanup rules
- [ ] Export/import configurations

## Simplified Initial Architecture

### Phase 1 Minimal Components
```csharp
// Simplified for initial development
public class BasicChatService
{
    public async Task<string> SendMessageAsync(string message)
    {
        // Direct HTTP call, no caching, minimal error handling
        var response = await _httpClient.PostAsync(endpoint, content);
        return await response.Content.ReadAsStringAsync();
    }
}

public class BasicModelManager
{
    private ModelInfo _currentModel;
    
    public void SwitchModel(string modelId)
    {
        // Simple switching, no performance tracking
        _currentModel = _availableModels.FirstOrDefault(m => m.Id == modelId);
    }
}

public class BasicRAGEngine
{
    public List<string> SearchContext(string query)
    {
        // Simple string matching, no vector embeddings initially
        return _documents.Where(d => d.Contains(query)).ToList();
    }
}
```

### Deferred Features (Phase 4+)
- **Comprehensive Logging**: Detailed logging with levels and file rotation
- **Advanced Caching**: Multi-level caching with smart invalidation
- **Unit Testing**: Full test coverage with mocking
- **Performance Monitoring**: Detailed metrics and profiling
- **Error Recovery**: Sophisticated retry and fallback mechanisms
- **Memory Management**: Advanced memory optimization
- **Background Processing**: Queue management and throttling

## Development Strategy

### Rapid Development Approach

**Phase 1-3 Focus**: Get core functionality working quickly
- **No Comprehensive Logging**: Use simple console/debug output only
- **No Unit Testing**: Focus on manual testing and core functionality
- **No Advanced Caching**: Direct API calls, simple in-memory storage
- **Minimal Error Handling**: Basic try-catch, no retry mechanisms
- **Simple UI**: Basic WPF without advanced styling
- **Direct Implementation**: No complex abstractions initially

**Benefits of This Approach**:
- ✅ Faster time to working prototype
- ✅ Earlier user feedback
- ✅ Reduced initial complexity
- ✅ Focus on core value proposition
- ✅ Easier debugging of core issues

**Phase 4+ Enhancement**: Add production-ready features
- **Comprehensive Logging**: Structured logging with Serilog
- **Full Test Coverage**: Unit, integration, and UI tests
- **Advanced Caching**: Multi-level, intelligent cache management
- **Robust Error Handling**: Retry, fallback, and recovery
- **Professional UI**: Polished styling and animations
- **Performance Optimization**: Profiling and optimization

### Technical Debt Management

**Acceptable Technical Debt (Phases 1-3)**:
- Direct HTTP calls without caching
- Simple error messages without detailed logging
- Manual testing instead of automated tests
- Basic UI without advanced styling
- Minimal configuration validation
- Simple string-based context search (before vector embeddings)

**Must Address in Phase 4+**:
- Add comprehensive logging infrastructure
- Implement proper caching strategies
- Build complete test suite
- Add robust error handling and recovery
- Optimize performance and memory usage
- Polish user interface and experience

### Development Priorities

**Phase 1**: Make it work
- Basic chat functionality
- Simple model switching
- Minimal configuration

**Phase 2**: Make it useful
- Code completion
- RAG integration
- Configuration UI

**Phase 3**: Make it smart
- Refactoring capabilities
- Code cleanup
- Multi-language support

**Phase 4**: Make it robust
- Logging and monitoring
- Caching and performance
- Testing and quality

**Phase 5**: Make it production-ready
- Error handling and recovery
- Optimization and polish
- Advanced features

## Configuration & Settings

### Settings Management
```csharp
public class A3sistSettings
{
    public static A3sistSettings Instance { get; private set; }
    
    public LLMConfiguration LLM { get; set; }
    public UIConfiguration UI { get; set; }
    public FeatureConfiguration Features { get; set; }
    
    public static void Load()
    {
        var settingsPath = GetSettingsPath();
        if (File.Exists(settingsPath))
        {
            var json = File.ReadAllText(settingsPath);
            Instance = JsonSerializer.Deserialize<A3sistSettings>(json);
        }
        else
        {
            Instance = new A3sistSettings();
            SetDefaults();
        }
    }
    
    public void Save()
    {
        var json = JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(GetSettingsPath(), json);
    }
}
```

### Feature Toggle System
```csharp
public class FeatureManager
{
    private readonly A3sistSettings _settings;
    
    public bool IsChatEnabled => _settings.Features.EnableChat;
    public bool IsAutoCompleteEnabled => _settings.Features.EnableAutoComplete;
    public bool IsAgentModeEnabled => _settings.Features.EnableAgent;
    public bool IsRefactoringEnabled => _settings.Features.EnableRefactoring;
    
    public void ToggleFeature(string featureName, bool enabled)
    {
        switch (featureName.ToLower())
        {
            case "chat":
                _settings.Features.EnableChat = enabled;
                break;
            case "autocomplete":
                _settings.Features.EnableAutoComplete = enabled;
                break;
            // Additional features...
        }
        _settings.Save();
    }
}
```

## Security & Privacy Considerations

### Data Protection Strategy
- **Privacy-First Design**: Local processing by default with explicit opt-in for remote services
- **Granular Control**: Users choose what data (if any) can be sent to remote services
- **Secure API Key Storage**: Encrypted storage of API keys using Windows DPAPI
- **Code Privacy Options**: Separate settings for sharing code vs. general text with remote services
- **Transparent Processing**: Clear indication of whether processing is local or remote

### Hybrid Security Implementation
```csharp
public class HybridSecurityManager
{
    private readonly ISecureStorage _secureStorage;
    private readonly UserPreferences _userPreferences;
    
    public async Task<bool> CanSendToRemoteAsync(string content, ContentType contentType)
    {
        // Check user privacy preferences
        if (!_userPreferences.AllowRemoteProcessing)
            return false;
            
        // Special handling for code content
        if (contentType == ContentType.Code && !_userPreferences.ShareCodeWithRemote)
            return false;
            
        // Check for sensitive patterns
        if (ContainsSensitiveData(content))
            return false;
            
        return true;
    }
    
    public void StoreApiKey(string provider, string apiKey)
    {
        var encryptedKey = ProtectedData.Protect(
            Encoding.UTF8.GetBytes(apiKey),
            GetEntropy(),
            DataProtectionScope.CurrentUser);
            
        _secureStorage.Store($"api_key_{provider}", encryptedKey);
    }
    
    public string RetrieveApiKey(string provider)
    {
        var encryptedKey = _secureStorage.Retrieve($"api_key_{provider}");
        if (encryptedKey == null) return null;
        
        var decryptedBytes = ProtectedData.Unprotect(
            encryptedKey,
            GetEntropy(),
            DataProtectionScope.CurrentUser);
            
        return Encoding.UTF8.GetString(decryptedBytes);
    }
    
    private bool ContainsSensitiveData(string content)
    {
        // Check for common sensitive patterns
        var sensitivePatterns = new[]
        {
            @"password\s*=\s*['\"].*['\"]?",
            @"api[_-]?key\s*=\s*['\"].*['\"]?",
            @"token\s*=\s*['\"].*['\"]?",
            @"secret\s*=\s*['\"].*['\"]?",
            @"\b(?:\d{4}[\s-]?){3}\d{4}\b", // Credit card pattern
            @"\b[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Z|a-z]{2,}\b" // Email pattern
        };
        
        return sensitivePatterns.Any(pattern => 
            Regex.IsMatch(content, pattern, RegexOptions.IgnoreCase));
    }
}

public class LocalConfigurationManager
{
    public void StoreConfiguration(A3sistConfiguration config)
    {
        // Sanitize config before storage (remove sensitive data)
        var sanitizedConfig = SanitizeConfiguration(config);
        
        var json = JsonSerializer.Serialize(sanitizedConfig, new JsonSerializerOptions { WriteIndented = true });
        
        var localPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "A3sist",
            "config.json");
            
        Directory.CreateDirectory(Path.GetDirectoryName(localPath));
        File.WriteAllText(localPath, json);
    }
    
    private A3sistConfiguration SanitizeConfiguration(A3sistConfiguration config)
    {
        // Create a copy without sensitive data for local storage
        var sanitized = JsonSerializer.Deserialize<A3sistConfiguration>(
            JsonSerializer.Serialize(config));
            
        // Clear API keys from the config copy (they're stored separately encrypted)
        sanitized.LLMSettings.ApiKeys?.Clear();
        sanitized.RAGSettings.RemoteConfig?.ApiKeys?.Clear();
        
        return sanitized;
    }
}
```

## Performance Optimization

### Caching Strategy
```csharp
public class CompletionCache
{
    private readonly MemoryCache _cache;
    private readonly TimeSpan _defaultExpiry = TimeSpan.FromMinutes(5);
    
    public async Task<CompletionResult> GetOrCreateAsync(
        string cacheKey,
        Func<Task<CompletionResult>> factory)
    {
        if (_cache.TryGetValue(cacheKey, out CompletionResult cached))
        {
            return cached;
        }
        
        var result = await factory();
        _cache.Set(cacheKey, result, _defaultExpiry);
        return result;
    }
}
```

### Background Processing
```csharp
public class BackgroundTaskManager
{
    private readonly BackgroundTaskScheduler _scheduler;
    
    public void ScheduleIndexing(string workspacePath)
    {
        _scheduler.QueueBackgroundWorkItem(async token =>
        {
            await IndexWorkspaceAsync(workspacePath, token);
        });
    }
    
    public void ScheduleCodeAnalysis(Document document)
    {
        _scheduler.QueueBackgroundWorkItem(async token =>
        {
            await AnalyzeDocumentAsync(document, token);
        });
    }
}
```

