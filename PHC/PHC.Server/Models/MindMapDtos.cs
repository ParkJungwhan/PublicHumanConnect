// Models/MindMapDtos.cs
using System.Text.Json.Serialization;

namespace PHC.Server.Models;

// simple-mind-map 가 기대하는 노드 구조
public sealed class MindNode
{
    [JsonPropertyName("text")] public string Text { get; init; } = "";
    [JsonPropertyName("children")] public List<MindNode>? Children { get; init; }
    [JsonPropertyName("slug")] public string? Slug { get; init; }
    [JsonPropertyName("edge")] public object? Edge { get; init; }  // 관계 정보(선택)
    [JsonPropertyName("meta")] public Dictionary<string, object>? Meta { get; init; }
}

// simple-mind-map 데이터 래퍼
public sealed class MindMapData
{
    [JsonPropertyName("nodeData")] public MindNode NodeData { get; init; } = new();

    // (선택) 보기 옵션: theme/layout/view 등 라이브러리 옵션을 같이 내려줄 수 있음
    [JsonPropertyName("theme")] public string? Theme { get; init; } = "default";

    [JsonPropertyName("layout")] public string? Layout { get; init; } = "logicalStructure";
    [JsonPropertyName("view")] public object? View { get; init; } = new { fit = true, transformOnWheel = true };
}