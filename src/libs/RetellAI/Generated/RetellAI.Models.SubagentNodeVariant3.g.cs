
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SubagentNodeVariant3
    {
        /// <summary>
        /// Type of the node
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::RetellAI.JsonConverters.SubagentNodeVariant3TypeJsonConverter))]
        public global::RetellAI.SubagentNodeVariant3Type Type { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("instruction")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::RetellAI.NodeInstructionPrompt Instruction { get; set; }

        /// <summary>
        /// For conversation and subagent nodes, transitions after the agent finishes speaking, without waiting for a user response. Use as the node's only outgoing edge.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("skip_response_edge")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::RetellAI.JsonConverters.SkipResponseEdgeJsonConverter))]
        public global::RetellAI.SkipResponseEdge? SkipResponseEdge { get; set; }

        /// <summary>
        /// Allow skipping this node when its questions are already answered in the current conversation or in saved contact memory when memory reading is enabled.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("skippable")]
        public bool? Skippable { get; set; }

        /// <summary>
        /// For conversation and subagent nodes, transitions unconditionally after the user responds. Use as the node's only outgoing edge.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("always_edge")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::RetellAI.JsonConverters.AlwaysEdgeJsonConverter))]
        public global::RetellAI.AlwaysEdge? AlwaysEdge { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("edges")]
        public global::System.Collections.Generic.IList<global::RetellAI.NodeEdge>? Edges { get; set; }

        /// <summary>
        /// Fallback transition used when no conditional edge or global-node condition matches. Evaluated at the same point as the node's conditional edges; for conversation and subagent nodes, an unmatched user response follows this edge.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("else_edge")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::RetellAI.JsonConverters.ElseEdgeJsonConverter))]
        public global::RetellAI.ElseEdge? ElseEdge { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("finetune_conversation_examples")]
        public global::System.Collections.Generic.IList<global::RetellAI.NodeFinetuneConversationExample>? FinetuneConversationExamples { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("finetune_transition_examples")]
        public global::System.Collections.Generic.IList<global::RetellAI.NodeFinetuneTransitionExample>? FinetuneTransitionExamples { get; set; }

        /// <summary>
        /// Knowledge base IDs for RAG (Retrieval-Augmented Generation).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("knowledge_base_ids")]
        public global::System.Collections.Generic.IList<string>? KnowledgeBaseIds { get; set; }

        /// <summary>
        /// Flow-level knowledge_base_ids hidden on this node. IDs in this node's knowledge_base_ids are still used. An ID is cleared from this list when it is removed from the flow-level knowledge_base_ids.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("excluded_kb_ids")]
        public global::System.Collections.Generic.IList<string>? ExcludedKbIds { get; set; }

        /// <summary>
        /// Knowledge base IDs added to the as-needed tool on this node.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("as_needed_knowledge_base_ids")]
        public global::System.Collections.Generic.IList<string>? AsNeededKnowledgeBaseIds { get; set; }

        /// <summary>
        /// Flow-level as_needed_knowledge_base_ids hidden on this node. IDs in this node's as_needed_knowledge_base_ids are still used. An ID is cleared from this list when it is removed from the flow-level as_needed_knowledge_base_ids.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("excluded_as_needed_kb_ids")]
        public global::System.Collections.Generic.IList<string>? ExcludedAsNeededKbIds { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("kb_config")]
        public global::RetellAI.KBConfig? KbConfig { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("as_needed_kb_config")]
        public global::RetellAI.AsNeededKBConfig? AsNeededKbConfig { get; set; }

        /// <summary>
        /// The tool ids of the tools defined in main conversation flow or component that can be used in this subagent node.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tool_ids")]
        public global::System.Collections.Generic.IList<string>? ToolIds { get; set; }

        /// <summary>
        /// The tools owned by this subagent node. This includes other tool types like transfer_call, agent_swap, etc.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tools")]
        public global::System.Collections.Generic.IList<global::RetellAI.Tool>? Tools { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SubagentNodeVariant3" /> class.
        /// </summary>
        /// <param name="instruction"></param>
        /// <param name="type">
        /// Type of the node
        /// </param>
        /// <param name="skipResponseEdge">
        /// For conversation and subagent nodes, transitions after the agent finishes speaking, without waiting for a user response. Use as the node's only outgoing edge.
        /// </param>
        /// <param name="skippable">
        /// Allow skipping this node when its questions are already answered in the current conversation or in saved contact memory when memory reading is enabled.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="alwaysEdge">
        /// For conversation and subagent nodes, transitions unconditionally after the user responds. Use as the node's only outgoing edge.
        /// </param>
        /// <param name="edges"></param>
        /// <param name="elseEdge">
        /// Fallback transition used when no conditional edge or global-node condition matches. Evaluated at the same point as the node's conditional edges; for conversation and subagent nodes, an unmatched user response follows this edge.
        /// </param>
        /// <param name="finetuneConversationExamples"></param>
        /// <param name="finetuneTransitionExamples"></param>
        /// <param name="knowledgeBaseIds">
        /// Knowledge base IDs for RAG (Retrieval-Augmented Generation).
        /// </param>
        /// <param name="excludedKbIds">
        /// Flow-level knowledge_base_ids hidden on this node. IDs in this node's knowledge_base_ids are still used. An ID is cleared from this list when it is removed from the flow-level knowledge_base_ids.
        /// </param>
        /// <param name="asNeededKnowledgeBaseIds">
        /// Knowledge base IDs added to the as-needed tool on this node.
        /// </param>
        /// <param name="excludedAsNeededKbIds">
        /// Flow-level as_needed_knowledge_base_ids hidden on this node. IDs in this node's as_needed_knowledge_base_ids are still used. An ID is cleared from this list when it is removed from the flow-level as_needed_knowledge_base_ids.
        /// </param>
        /// <param name="kbConfig"></param>
        /// <param name="asNeededKbConfig"></param>
        /// <param name="toolIds">
        /// The tool ids of the tools defined in main conversation flow or component that can be used in this subagent node.
        /// </param>
        /// <param name="tools">
        /// The tools owned by this subagent node. This includes other tool types like transfer_call, agent_swap, etc.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SubagentNodeVariant3(
            global::RetellAI.NodeInstructionPrompt instruction,
            global::RetellAI.SubagentNodeVariant3Type type,
            global::RetellAI.SkipResponseEdge? skipResponseEdge,
            bool? skippable,
            global::RetellAI.AlwaysEdge? alwaysEdge,
            global::System.Collections.Generic.IList<global::RetellAI.NodeEdge>? edges,
            global::RetellAI.ElseEdge? elseEdge,
            global::System.Collections.Generic.IList<global::RetellAI.NodeFinetuneConversationExample>? finetuneConversationExamples,
            global::System.Collections.Generic.IList<global::RetellAI.NodeFinetuneTransitionExample>? finetuneTransitionExamples,
            global::System.Collections.Generic.IList<string>? knowledgeBaseIds,
            global::System.Collections.Generic.IList<string>? excludedKbIds,
            global::System.Collections.Generic.IList<string>? asNeededKnowledgeBaseIds,
            global::System.Collections.Generic.IList<string>? excludedAsNeededKbIds,
            global::RetellAI.KBConfig? kbConfig,
            global::RetellAI.AsNeededKBConfig? asNeededKbConfig,
            global::System.Collections.Generic.IList<string>? toolIds,
            global::System.Collections.Generic.IList<global::RetellAI.Tool>? tools)
        {
            this.Type = type;
            this.Instruction = instruction ?? throw new global::System.ArgumentNullException(nameof(instruction));
            this.SkipResponseEdge = skipResponseEdge;
            this.Skippable = skippable;
            this.AlwaysEdge = alwaysEdge;
            this.Edges = edges;
            this.ElseEdge = elseEdge;
            this.FinetuneConversationExamples = finetuneConversationExamples;
            this.FinetuneTransitionExamples = finetuneTransitionExamples;
            this.KnowledgeBaseIds = knowledgeBaseIds;
            this.ExcludedKbIds = excludedKbIds;
            this.AsNeededKnowledgeBaseIds = asNeededKnowledgeBaseIds;
            this.ExcludedAsNeededKbIds = excludedAsNeededKbIds;
            this.KbConfig = kbConfig;
            this.AsNeededKbConfig = asNeededKbConfig;
            this.ToolIds = toolIds;
            this.Tools = tools;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SubagentNodeVariant3" /> class.
        /// </summary>
        public SubagentNodeVariant3()
        {
        }

    }
}