using System;
using System.Collections.Generic;
using System.Text;

namespace CMS.Core.DTOs
{
    public class ResponseOpenAICompletions
    {
        public string Id { get; set; }
        public string Object { get; set; }
        public long Created { get; set; }
        public string Model { get; set; }
        public Choice[] Choices { get; set; }
        public Usage Usage { get; set; }
    }

    public class Choice
    {
        public string Text { get; set; }
        public int Index { get; set; }
        public int? UserInteraction { get; set; }
        public int? ErrorHandling { get; set; }
        public int ClarityAndSimplicity { get; set; }
        public int? RelativePerformance { get; set; }
        public string FinishReason { get; set; }
    }

    public class Usage
    {
        public int PromptTokens { get; set; }
        public int CompletionTokens { get; set; }
        public int TotalTokens { get; set; }
    }
}
