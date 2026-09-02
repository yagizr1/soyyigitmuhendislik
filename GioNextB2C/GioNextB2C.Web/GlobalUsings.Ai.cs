// AI sözleşmeleri GioAnaWeb.Core/Ai'ye taşındı; iki uygulama da aynı istemciyi kullanıyor.
// Bu takma adlar sayesinde mevcut çağıranların (AiContentService, AiAssistantService,
// SemanticSearchService, AdminAiController, AiChatPublicController, AiInsightService,
// BulkTranslationService) tek satırı bile değişmedi.
global using IAiRouter = GioAnaWeb.Core.Ai.IAiRouter;
global using IAiProvider = GioAnaWeb.Core.Ai.IAiProvider;
global using AiChatMessage = GioAnaWeb.Core.Ai.AiChatMessage;
global using AiChatResult = GioAnaWeb.Core.Ai.AiChatResult;
