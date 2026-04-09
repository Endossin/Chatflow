using System.ComponentModel.DataAnnotations;

namespace Chatflow.DTOs;

public record RegisterDto(
    [Required, MinLength(3)] string Username,
    [Required, MinLength(6)] string Password
);

public record LoginDto(
    [Required] string Username,
    [Required] string Password
);