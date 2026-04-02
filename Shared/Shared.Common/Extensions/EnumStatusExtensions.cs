using Shared.Common.Dtos;

namespace Shared.Common.Extensions;

public static class EnumStatusExtensions
{
    public static List<StatusOptionDto> ToStatusOptions<TEnum>(Func<TEnum, string>? displayNameResolver = null)
        where TEnum : struct, Enum
    {
        return Enum.GetValues<TEnum>()
            .Select(value => new StatusOptionDto
            {
                Value = Convert.ToInt32(value),
                Name = value.ToString(),
                DisplayName = displayNameResolver?.Invoke(value) ?? value.ToString()
            })
            .OrderBy(option => option.Value)
            .ToList();
    }
}
