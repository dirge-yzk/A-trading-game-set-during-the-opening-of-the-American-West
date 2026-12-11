# Desktop UI (development branch)

Run: `dotnet run --project src/Frontier.Desktop` (.NET 10 SDK).
Build: `dotnet build Frontier.slnx`. Tests: `dotnet test`.

Implemented: manual market transactions, real town coordinates and active routes, route selection and supply/cost estimates, integrated prices, weight and cash checks, daily world evolution, railway construction reports, newspaper and telegraph price records, freight offers and arrival settlement, recent transaction ledger, outfit exchange at local market prices, and retirement endings.

The bot remains Sim.step; desktop uses Sim.stepWith. No market update formulas are duplicated. Travel is synchronous and consumes provisions before departure; closures during travel are not replanned. Remote prices use historical stocks and current cell parameters, and are approximate when configuration changes. Freight penalties are collected at delivery; outstanding liabilities are not deducted from displayed assets. Rig storage and rail-only travel are supported; general merchandise storage and rumors remain open. Local single-slot JSON saves rebuild derived analysis on load; saves require matching data hashes. Serialization round-trip and malformed-save testing are still required. Retirement is immediate after all consignments are settled; a confirmation dialog is not yet implemented.

Not compiled or smoke-tested in the authoring environment. Verify fractional trades, insufficient funds/capacity, route selection, provisions, travel, newspaper and telegraph, contract acceptance and delivery, late delivery, waiting, rail progress, and window layout.
