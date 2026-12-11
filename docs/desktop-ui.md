# Desktop UI spike

.NET 10 SDK: `dotnet run --project src/Frontier.Desktop`.

Initial manual trading UI: real market cells, integrated transaction prices, cargo limits, travel provisions, route costs, daily world evolution, and railway status. The existing bot remains the default Sim.step policy. Sim.stepWith accepts a separate player action.

This is an unverified implementation spike, not a finished game. Build and desktop smoke testing are required. Map graphics, travel animation, information services, contracts, storage, save/load, retirement and outfit changes remain to be implemented. Travel is currently resolved synchronously and provisions are consumed up front; refine to daily travel before release. No equilibrium formulas are duplicated.
