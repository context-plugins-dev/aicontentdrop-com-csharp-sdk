using System;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Enum;

namespace AicontentdropCom.Models.Enums;

/// <summary>
/// <c>own_work</c>: the caller made it. <c>licensed</c>: the caller holds a licence for it. <c>permission</c>: the rights holder agreed to this use.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Basis>))]
public sealed class Basis : OpenStringEnum<Basis>
{
    private Basis(string value) : base(value)
    {
    }

    public static readonly Basis OwnWork = new("own_work");

    public static readonly Basis Licensed = new("licensed");

    public static readonly Basis Permission = new("permission");

    public TResult Match<TResult>(Func<TResult> onOwnWork,
        Func<TResult> onLicensed,
        Func<TResult> onPermission,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OwnWork => onOwnWork(),
            _ when this == Licensed => onLicensed(),
            _ when this == Permission => onPermission(),
            _ => otherwise(Value)
        };

    public void Match(Action onOwnWork, Action onLicensed, Action onPermission, Action<string> otherwise)
    {
        if (this == OwnWork) onOwnWork();
        else if (this == Licensed) onLicensed();
        else if (this == Permission) onPermission();
        else otherwise(Value);
    }
}
