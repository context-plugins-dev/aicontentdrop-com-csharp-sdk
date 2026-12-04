using System;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Enum;

namespace AicontentdropCom.Models.Enums;

/// <summary>
/// Which answer set the query was routed to
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ResponseType>))]
public sealed class ResponseType : OpenStringEnum<ResponseType>
{
    private ResponseType(string value) : base(value)
    {
    }

    public static readonly ResponseType ModelCatalogue = new("model_catalogue");

    public static readonly ResponseType Articles = new("articles");

    public TResult Match<TResult>(Func<TResult> onModelCatalogue,
        Func<TResult> onArticles,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ModelCatalogue => onModelCatalogue(),
            _ when this == Articles => onArticles(),
            _ => otherwise(Value)
        };

    public void Match(Action onModelCatalogue, Action onArticles, Action<string> otherwise)
    {
        if (this == ModelCatalogue) onModelCatalogue();
        else if (this == Articles) onArticles();
        else otherwise(Value);
    }
}
