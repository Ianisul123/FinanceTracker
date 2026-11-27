using System;

namespace DAL
{
    public sealed record AdminUserRow(
        int Id,
        string Name,
        string Email,
        string Plan,
        DateTime? PremiumUntil,
        string Role
    );
}
