# Product Brief

## Summary

**SASD Repackager** is an open-source Windows repackaging tool written in C#. It captures system changes before and after software installation, helps users review the detected differences, reduces background noise, and prepares reproducible packaging projects for later export.

This document is intentionally brief. It provides a shared public orientation for contributors without exposing internal planning detail.

## Purpose

The project aims to provide a modern and understandable repackaging workflow for Windows software packaging tasks. The focus is on transparency, maintainability, and reproducibility.

## Target Users

SASD Repackager is intended for:

- Windows packagers
- system administrators
- deployment engineers
- technical teams that need auditable packaging workflows

## Initial Focus

The first public implementation should concentrate on a small, robust workflow:

1. Create a repackaging project
2. Capture a baseline snapshot
3. Run an installer
4. Capture the changed system state
5. Review detected changes
6. Reduce unrelated background noise
7. Prepare exportable project data

## Core Principles

- Keep the first version small and reliable
- Make captured changes understandable and reviewable
- Prefer a clear internal project model over opaque conversion steps
- Build with long-term maintainability in mind
- Keep the workflow useful for real-world Windows packaging

## Near-Term Deliverables

The repository currently aims to establish:

- a file system snapshot model
- a registry snapshot model
- a diff engine for baseline and post-installation state
- cleanup and filtering support
- a project structure that can later feed exporter backends

## Project Status

The repository is currently in the planning and design phase. The next steps are documentation, architecture preparation, feature analysis, and technical implementation planning.
