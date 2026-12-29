namespace CotacaoForja.Core.Services;

public enum ConsignmentOpeningState
{
    FunctionMenuCollapsed,
    FunctionMenuExpanded,
    ConsignmentOpen
}

/// <summary>Sequência de abertura, sem reenviar ações cujo resultado seja incerto.</summary>
public static class ConsignmentOpeningFlow
{
    public static async Task ExecuteAsync(Func<ConsignmentOpeningState> readState, Action expandFunctionMenu,
        Action openConsignment, Func<ConsignmentOpeningState, CancellationToken, Task> waitForState,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var state = readState();
        if (state == ConsignmentOpeningState.ConsignmentOpen) return;
        if (state == ConsignmentOpeningState.FunctionMenuCollapsed)
        {
            expandFunctionMenu();
            await waitForState(ConsignmentOpeningState.FunctionMenuExpanded, cancellationToken).ConfigureAwait(false);
            cancellationToken.ThrowIfCancellationRequested();
            state = readState();
        }
        if (state == ConsignmentOpeningState.ConsignmentOpen) return;
        if (state != ConsignmentOpeningState.FunctionMenuExpanded)
            throw new InvalidOperationException("O menu Função foi recolhido antes de abrir a consignação.");
        cancellationToken.ThrowIfCancellationRequested();
        openConsignment();
        await waitForState(ConsignmentOpeningState.ConsignmentOpen, cancellationToken).ConfigureAwait(false);
        cancellationToken.ThrowIfCancellationRequested();
        if (readState() != ConsignmentOpeningState.ConsignmentOpen)
            throw new InvalidOperationException("A abertura da consignação não permaneceu confirmada.");
    }
}
