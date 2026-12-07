See detailed description of this project in [SimpleSimulatorTask.md](SimpleSimulatorTask.md). This
document describes a few details and decisions related to my implementation. 

Use `-h` or `--help` flag to show available options for the `SimpleSimulator`.

## AI contribution

I designed and created whole `SimpleSimulator` project by myself, only asking 
AI for necessary knowledge, e.g. how to use protobuf library or udp client. 

This document was not touched by LLM.

The second part, `SimpleManager`, was generated mostly by AI.
Code style and design was established in the first part and AI completed
the second part on that basis.

AI decision worth noting is that it choose to establish a registry for entities in `SimpleManager`. This makes sense - although
states of all simulated entities are periodically received, several requirements bring the need to remember them, e.g. noticing new entity, entity deactivation or timeout, difference in frequencies of state printing to console and of updating the state.

## Architecture and design tradeoffs

**Configuration sources and setup are separated from domain code, DI is used**

Configuration and Options patterns, which are standard ways in .NET to approach configurability, are used in both projects. Classes that represent configuration model are suffixed with `Options`.
Dependencies are injected using standard DI container, which is built in composition roots (Program.cs files).

Background services (`IHostedService`) are used to execute work in parallel, as given by requirements. 
`Simulator` updates simulated entities on given frequency, `StateReporter` collects and sends state over UDP, `Controllers` change entities' velocity. Mutually exclusive access to entity states is guarded by `SemaphoreSlim` to prevent race conditions. 

The services providing inputs to the simulation are suffixed with `Controller`. `KeySimluationController` and `RandomVelocitySimluationController` are implemented and one is chosen in configuration.

**I decided to use Task based parallelism instead of direct work with threads.**

The reason is its more modern, convenient, flexible and maintainable approach.
The .NET IHostedServices - parallel background workers fits into this well. 

Under the hood, a thread pool is used by default. 
Even though Tasks are primarily about concurrency, thread pool with more threads on multicore CPU will 
still achieve real parallelism. 

** Domain and serialization model are coupled together. **

This is general drawback of OOP paradigm, which says behavior and data come together (under a class).  

We could, without a problem, mix in functional design and separate serialization into different layer.
For this project I chose simpler design and just put serialization responsibilities to domain classes next to data being
serialized. 

## Requirements

Mandatory requirements were implemented, with a few optional enhancements:
- Multiple Entities Simulation
- Graceful shutdown
- Keyboard input
- Advanced architecture

There is a requirement inconsistency: Requirements regarding velocity control once say to implement it exactly, but later to implement it randomly. I implemented former version.

section 1.1:

>Every two seconds, randomly select one velocity component (x or y) and assign it a random value in the range every two seconds. Every ten seconds, enter a stationary period lasting five seconds, during which both velocity components are set to zero.

Section 1.3:

>Generate movement inputs randomly, including periods of movement and periods without movement.
