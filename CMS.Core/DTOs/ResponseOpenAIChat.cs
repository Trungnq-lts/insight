using System;
using System.Collections.Generic;
using System.Text;

namespace CMS.Core.DTOs
{
    public class ResponseOpenAIChat
    {
        public string Id { get; set; }
        public string Object { get; set; }
        public long Created { get; set; }
        public string Model { get; set; }
        public ChoiceChat[] Choices { get; set; }
        public UsageChat Usage { get; set; }
    }

    public class ChoiceChat
    {
        public int Index { get; set; }
        public Message Message { get; set; }
        public string FinishReason { get; set; }
    }

    public class Message
    {
        public string Role { get; set; }
        public string Content { get; set; }
    }
    public class UsageChat
    {
        public int PromptTokens { get; set; }
        public int CompletionTokens { get; set; }
        public int TotalTokens { get; set; }
    }
}
