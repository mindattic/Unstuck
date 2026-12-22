namespace Unstuck.Core.Recovery;

/// <summary>Runs the recovery: <see cref="UnstuckRunner"/>, or a stand-in where <c>unstuck.ps1</c> must not run.</summary>
public interface IRecoveryRunner
{
    /// <summary>Null, already completed, when no run was started: one is in progress or has only just finished.</summary>
    Task<RecoveryResult?> RunAsync(RecoveryOptions options = RecoveryOptions.None);
}
