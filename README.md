# GamingFer | Bob’s Track Builder modernization

**Making real-world racing environments easier to build.**

GamingFer is an independent sim-racing development initiative based in Colombia, focused on recreating real circuits and rally stages with a strong emphasis on geographical accuracy and believable driving environments.

## Why this project exists

Bob’s Track Builder (BTB) remains a useful tool for creating racing environments, but its original workflows struggle with the size and complexity of modern, geographically accurate projects. Editing terrain after placing objects can become frustratingly slow, and building long rally stages requires repetitive manual work.

Rather than abandon a familiar tool, this project extends its useful capabilities while preserving the original workflow.

## How the work is being done

Development combines hands-on track-building experience, AI-assisted software engineering, iterative testing, and feedback from real modelling projects. Changes are introduced incrementally, with the goal of improving productivity without sacrificing the control that a track creator needs.

## Progress to date

As of November 2026, the project has delivered and tested improvements in:

- **Terrain editing:** the ability to defer expensive object updates while editing terrain and recalculate them explicitly.
- **Large-project usability:** targeted improvements to object positioning, terrain calculations, selection and editing workflows.
- **Terrain construction:** improved polygon filling, adaptive mesh generation, and more reliable treatment of complex boundaries.
- **Real-world elevation data:** importing geographically referenced elevation rasters and associated aerial colours, with smoother elevation interpolation.

Additional development candidates extend the workflow to long rally routes, including route segmentation, shared elevation references and terrain data generation. These are undergoing validation rather than being presented as finished features.

## What comes next

The current round introduces a dedicated **Rally** workspace in BTB and a large-scale surface mesh generator.

The broader roadmap aims to connect real-world routes, elevation data, aerial imagery and AI-based landscape classification. The goal is to accelerate the creation of authentic environments, from road corridors to vegetation and buildings, while keeping the final result editable by the creator.

## Project tracking

This private repository tracks the project’s progress, planned improvements and validation through [GitHub Issues](https://github.com/balamacab/BTB/issues). Proposed capabilities are distinguished from completed and validated work.

This is an independent extension and research effort; it is not an official release of Bob’s Track Builder and does not imply affiliation with its original developer. Original proprietary software is not distributed through this repository.
