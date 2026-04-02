# SASD Repackager

**SASD Repackager** is a modern open-source Windows repackaging tool written in C#. It is designed to capture system changes before and after a software installation, review the detected differences, filter out background noise, and turn the result into clean, reproducible packaging projects.

![SASD Repackager UI Preview](docs/images/sasd-repackager-ui-preview.png)

## Overview

Legacy repackaging tools proved that before-and-after system capture can be a practical way to analyze installers and create repeatable deployment packages. SASD Repackager continues that idea with a modern architecture, an auditable project model, and a workflow that fits current Windows packaging needs.

The goal is not to blindly clone a discontinued product. The goal is to build a clean, maintainable, open-source repackaging platform that can evolve step by step.

## Planned Core Workflow

1. Create a repackaging project
2. Capture a clean baseline snapshot
3. Run the target installer
4. Capture the post-installation state
5. Compare both snapshots
6. Review and clean up detected changes
7. Export the result into reusable packaging artifacts

## Planned Feature Areas

- File system snapshot and diff engine
- Registry snapshot and diff engine
- Review and cleanup workspace
- Noise filtering and exclusion rules
- Shortcut, service, and uninstall entry detection
- Internal project manifest for reproducible packaging
- Export pipeline for WiX-based installer generation
- CLI and desktop UI support
- Structured logging for traceability

## Product Direction

SASD Repackager is intended to start with a small but robust V1 scope:

- reliable capture of file and registry changes
- understandable review and cleanup process
- strong project structure and logging
- exportable project data instead of opaque one-shot conversion

Later versions may add richer capture environments, extended detection logic, and additional export targets.

## Why Open Source

Open packaging tools are valuable because they make build logic, capture logic, and transformation rules visible and reviewable. For technical teams, that means better trust, easier debugging, and a stronger foundation for long-term maintenance.

## Technology Direction

- **Language:** C#
- **Target platform:** Windows
- **Runtime:** .NET
- **UI direction:** modern Windows desktop UI
- **Packaging direction:** internal project model first, exporter backends second

## Documentation

- [Product Brief](docs/product-brief.md)

## Status

This repository is currently in the planning and design phase. The initial focus is on product scope, architecture, capture strategy, feature planning, and implementation preparation.

## Roadmap Ideas

- Define MVP scope and technical architecture
- Implement baseline and post-install snapshots
- Build the first diff engine
- Add review and cleanup features
- Introduce exporter support
- Harden with tests and real-world sample installers

## License

License selection is still open. A permissive open-source license such as MIT or Apache-2.0 is currently under consideration.
