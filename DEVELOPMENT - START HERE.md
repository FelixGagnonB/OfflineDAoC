# Developer start

Offline DAoC **0.37**, with this fork's 8v8 work (`v0.1.x`) on top. One source tree builds all
three editions. The custom Sluaghbinder class is controlled by the server setting
`classes / enable_sluaghbinder`: on in 0.37b (and by default), off in 0.37.
0.37c is either of them plus the new client (`source/new-client`), which plays on the same server.

Read these first:
- [docs/START-HERE.md](docs/START-HERE.md): every documentation file, with one line on each.
- [AGENTS.md](AGENTS.md): project rules and layout.
- [docs/PVP-8V8-HANDOVER.md](docs/PVP-8V8-HANDOVER.md): building, installing and undoing the 8v8 by yourself.
- [docs/DEVELOPMENT.md](docs/DEVELOPMENT.md): how to build, test, deploy and package.
- [source/new-client/README.md](source/new-client/README.md): the new client's source and how to run it.
- [docs/LLM-QUICKSTART.md](docs/LLM-QUICKSTART.md): how to customize with your own AI assistant.

Work in a copy of your playable folder, keep saves out of commits, and report
automated tests separately from in-game checks.
