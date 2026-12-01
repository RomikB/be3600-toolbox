namespace BE3600Toolbox.Core.Models;

public record SshCommandResult(int ExitCode, string Output, string Error)
{
    public bool IsSuccess => ExitCode == 0;
}
