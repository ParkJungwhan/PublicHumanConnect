// Models/UpsertDtos.cs
using System.ComponentModel.DataAnnotations;

namespace PHC.Server.Models;

// 사람 업서트
public sealed class UpsertPersonRequest
{
    [Required] public string Slug { get; set; } = default!;
    [Required] public string NameKo { get; set; } = default!;
    public string? NameEn { get; set; }
    public List<string>? Aka { get; set; }
    public string? Party { get; set; }
    public string? Birth { get; set; }   // ISO 날짜 문자열 등
    public Dictionary<string, object>? Extra { get; set; }
}

// 조직 업서트
public sealed class UpsertOrgRequest
{
    [Required] public string Slug { get; set; } = default!;
    [Required] public string NameKo { get; set; } = default!;
    public string? Type { get; set; }  // 정부/정당/기업 등
    public Dictionary<string, object>? Extra { get; set; }
}

// 관계 연결(사람-사람, 사람-조직 모두 지원)
public sealed class ConnectRequest
{
    [Required] public string FromSlug { get; set; } = default!;
    [Required] public string FromLabel { get; set; } = "Person"; // "Person" | "Org"
    [Required] public string ToSlug { get; set; } = default!;
    [Required] public string ToLabel { get; set; } = "Person";   // "Person" | "Org"

    // 관계 타입: CONNECTED | ALLY_OF | RIVAL_OF | AFFILIATED_WITH ...
    [Required] public string RelType { get; set; } = "CONNECTED";

    public double? Weight { get; set; }
    public string? Since { get; set; }     // "2022-01-01" 같은 문자열
    public string? Until { get; set; }
    public string? Role { get; set; }      // 예: '대표', '보좌관'
    public string? Source { get; set; }    // 출처 URL 등
}

// 벌크 업서트(선택)
public sealed class BulkUpsertRequest
{
    public List<UpsertPersonRequest>? People { get; set; }
    public List<UpsertOrgRequest>? Orgs { get; set; }
    public List<ConnectRequest>? Relations { get; set; }
}