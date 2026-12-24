
#nullable enable

namespace RetellAI
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class FunctionNodeVariant2
    {
        /// <summary>
        /// Type of the node
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::RetellAI.JsonConverters.FunctionNodeVariant2TypeJsonConverter))]
        public global::RetellAI.FunctionNodeVariant2Type Type { get; set; }

        /// <summary>
        /// Tool ID for function nodes
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tool_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ToolId { get; set; }

        /// <summary>
        /// Tool type for function nodes
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tool_type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::RetellAI.JsonConverters.FunctionNodeVariant2ToolTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::RetellAI.FunctionNodeVariant2ToolType ToolType { get; set; }

        /// <summary>
        /// Defaults to true for each function node submitted when creating or updating a flow or component. When true, the node's wait_for_result, speak_before_execution, speak_during_execution, enable_typing_sound, and instruction override the tool as a group. Set to false to inherit all five settings from the tool, including when resubmitting an existing node. Responses include the effective values.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("node_exec_settings_override")]
        public bool? NodeExecSettingsOverride { get; set; }

        /// <summary>
        /// During voice calls, finish speaking before starting this function. If the caller interrupts the speech, start the function when playback stops. Cannot be enabled with speak_during_execution. Ignored for chat and pre/post-session tools.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("speak_before_execution")]
        public bool? SpeakBeforeExecution { get; set; }

        /// <summary>
        /// Whether to speak during tool execution
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("speak_during_execution")]
        public bool? SpeakDuringExecution { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("instruction")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::RetellAI.JsonConverters.NodeInstructionJsonConverter))]
        public global::RetellAI.NodeInstruction? Instruction { get; set; }

        /// <summary>
        /// Whether to wait for tool result
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("wait_for_result")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool WaitForResult { get; set; }

        /// <summary>
        /// If true, play a typing sound while this function executes.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enable_typing_sound")]
        public bool? EnableTypingSound { get; set; }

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
        [global::System.Text.Json.Serialization.JsonPropertyName("finetune_transition_examples")]
        public global::System.Collections.Generic.IList<global::RetellAI.NodeFinetuneTransitionExample>? FinetuneTransitionExamples { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="FunctionNodeVariant2" /> class.
        /// </summary>
        /// <param name="toolId">
        /// Tool ID for function nodes
        /// </param>
        /// <param name="toolType">
        /// Tool type for function nodes
        /// </param>
        /// <param name="waitForResult">
        /// Whether to wait for tool result
        /// </param>
        /// <param name="type">
        /// Type of the node
        /// </param>
        /// <param name="nodeExecSettingsOverride">
        /// Defaults to true for each function node submitted when creating or updating a flow or component. When true, the node's wait_for_result, speak_before_execution, speak_during_execution, enable_typing_sound, and instruction override the tool as a group. Set to false to inherit all five settings from the tool, including when resubmitting an existing node. Responses include the effective values.
        /// </param>
        /// <param name="speakBeforeExecution">
        /// During voice calls, finish speaking before starting this function. If the caller interrupts the speech, start the function when playback stops. Cannot be enabled with speak_during_execution. Ignored for chat and pre/post-session tools.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="speakDuringExecution">
        /// Whether to speak during tool execution
        /// </param>
        /// <param name="instruction"></param>
        /// <param name="enableTypingSound">
        /// If true, play a typing sound while this function executes.
        /// </param>
        /// <param name="edges"></param>
        /// <param name="elseEdge">
        /// Fallback transition used when no conditional edge or global-node condition matches. Evaluated at the same point as the node's conditional edges; for conversation and subagent nodes, an unmatched user response follows this edge.
        /// </param>
        /// <param name="finetuneTransitionExamples"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public FunctionNodeVariant2(
            string toolId,
            global::RetellAI.FunctionNodeVariant2ToolType toolType,
            bool waitForResult,
            global::RetellAI.FunctionNodeVariant2Type type,
            bool? nodeExecSettingsOverride,
            bool? speakBeforeExecution,
            bool? speakDuringExecution,
            global::RetellAI.NodeInstruction? instruction,
            bool? enableTypingSound,
            global::System.Collections.Generic.IList<global::RetellAI.NodeEdge>? edges,
            global::RetellAI.ElseEdge? elseEdge,
            global::System.Collections.Generic.IList<global::RetellAI.NodeFinetuneTransitionExample>? finetuneTransitionExamples)
        {
            this.Type = type;
            this.ToolId = toolId ?? throw new global::System.ArgumentNullException(nameof(toolId));
            this.ToolType = toolType;
            this.NodeExecSettingsOverride = nodeExecSettingsOverride;
            this.SpeakBeforeExecution = speakBeforeExecution;
            this.SpeakDuringExecution = speakDuringExecution;
            this.Instruction = instruction;
            this.WaitForResult = waitForResult;
            this.EnableTypingSound = enableTypingSound;
            this.Edges = edges;
            this.ElseEdge = elseEdge;
            this.FinetuneTransitionExamples = finetuneTransitionExamples;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="FunctionNodeVariant2" /> class.
        /// </summary>
        public FunctionNodeVariant2()
        {
        }

    }
}