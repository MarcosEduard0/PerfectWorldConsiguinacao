using CotacaoForja.Core.Services;

namespace CotacaoForja.Tests;

internal static partial class Program
{
    private sealed class MenuFixture
    {
        public ConsignmentOpeningState State = ConsignmentOpeningState.FunctionMenuCollapsed;
        public List<string> Events { get; } = new();
        public Func<ConsignmentOpeningState, CancellationToken, Task>? WaitOverride;
        public Task Execute(CancellationToken token = default) => ConsignmentOpeningFlow.ExecuteAsync(
            () => State, () => Events.Add("expand"), () => Events.Add("shop"), Wait, token);
        private Task Wait(ConsignmentOpeningState target, CancellationToken token)
        {
            token.ThrowIfCancellationRequested(); Events.Add("wait:" + target);
            if (WaitOverride is not null) return WaitOverride(target, token);
            State = target; return Task.CompletedTask;
        }
    }
    private static async Task TestCollapsedFunctionMenu()
    {
        var fixture = new MenuFixture(); await fixture.Execute();
        AssertTrue(fixture.Events.SequenceEqual(new[] { "expand", "wait:FunctionMenuExpanded", "shop", "wait:ConsignmentOpen" }),
            "confirma expansão antes de abrir a loja");
        AssertEqual(ConsignmentOpeningState.ConsignmentOpen, fixture.State, "estado final aberto");
    }
    private static async Task TestExpandedFunctionMenu()
    {
        var fixture = new MenuFixture { State = ConsignmentOpeningState.FunctionMenuExpanded };
        await fixture.Execute();
        AssertTrue(fixture.Events.SequenceEqual(new[] { "shop", "wait:ConsignmentOpen" }), "não clicar no alternador Função");
    }
    private static async Task TestOpeningFlowAlreadyOpen()
    {
        var fixture = new MenuFixture { State = ConsignmentOpeningState.ConsignmentOpen };
        await fixture.Execute(); AssertEqual(0, fixture.Events.Count, "nenhum clique nem espera");
    }
    private static async Task TestFunctionExpansionTimeout()
    {
        var fixture = new MenuFixture { WaitOverride = (_, _) => throw new TimeoutException("Menu não abriu") };
        try { await fixture.Execute(); throw new Exception("Deveria interromper"); }
        catch (TimeoutException)
        { AssertEqual(1, fixture.Events.Count(e => e == "expand"), "uma expansão"); AssertTrue(!fixture.Events.Contains("shop"), "não clicar na loja"); }
    }
    private static async Task TestShopOpeningTimeout()
    {
        var fixture = new MenuFixture { State = ConsignmentOpeningState.FunctionMenuExpanded,
            WaitOverride = (_, _) => throw new TimeoutException("Loja não abriu") };
        try { await fixture.Execute(); throw new Exception("Deveria interromper"); }
        catch (TimeoutException) { AssertEqual(1, fixture.Events.Count(e => e == "shop"), "um clique sem repetir"); }
    }
    private static async Task TestExternalShopOpening()
    {
        var fixture = new MenuFixture();
        fixture.WaitOverride = (_, _) => { fixture.State = ConsignmentOpeningState.ConsignmentOpen; return Task.CompletedTask; };
        await fixture.Execute(); AssertTrue(!fixture.Events.Contains("shop"), "loja aberta externamente não é alternada");
    }
    private static async Task TestFunctionMenuCollapsedAgain()
    {
        var fixture = new MenuFixture { WaitOverride = (_, _) => Task.CompletedTask };
        try { await fixture.Execute(); throw new Exception("Deveria interromper"); }
        catch (InvalidOperationException)
        { AssertTrue(!fixture.Events.Contains("shop"), "sem clique depois de perder a expansão"); AssertEqual(1, fixture.Events.Count(e => e == "expand"), "sem nova tentativa"); }
    }
    private static async Task TestOpeningCancelledBeforeStart()
    {
        var fixture = new MenuFixture();
        try { await fixture.Execute(new CancellationToken(true)); throw new Exception("Deveria cancelar"); }
        catch (OperationCanceledException) { AssertEqual(0, fixture.Events.Count, "sem ações"); }
    }
    private static async Task TestOpeningCancelledAfterExpansion()
    {
        var fixture = new MenuFixture(); using var cts = new CancellationTokenSource();
        fixture.WaitOverride = (_, _) => { fixture.State = ConsignmentOpeningState.FunctionMenuExpanded; cts.Cancel(); return Task.CompletedTask; };
        try { await fixture.Execute(cts.Token); throw new Exception("Deveria cancelar"); }
        catch (OperationCanceledException) { AssertTrue(!fixture.Events.Contains("shop"), "sem abrir loja após cancelamento"); }
    }
}
