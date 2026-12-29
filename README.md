
# SmartFactory MES & Digital Twin

## Project Overview

가상 생산 설비와 MES 시스템을 연동하는 스마트팩토리 및
디지털 트윈 프로젝트입니다.

실제 제조 환경을 기반으로 가상 설비, PLC, IO Server,
MES Backend, Database, Desktop Client, Web Dashboard를
직접 설계하고 구현하는 것을 목표로 합니다.

## Project Goals

- Virtual Manufacturing Equipment
- PLC Simulation
- Industrial Communication
- Manufacturing Execution System (MES)
- Production and Quality Management
- LOT Tracking and Traceability
- Real-time Equipment Monitoring
- Digital Twin

## Development Environment

| Category | Technology | Target Version |
|---|---|---|
| OS | Windows | Windows 11 |
| IDE | Visual Studio Community | 2022 / 2026 |
| IDE | IntelliJ IDEA | TBD |
| IDE | Visual Studio Code | TBD |
| Game Engine | Unity | 2022.3 LTS |
| Render Pipeline | HDRP | 14.x |
| 3D Asset | Unity Factory | TBD |
| 3D Modeling | Blender | 4.5 LTS |
| Language | C# (Unity) | 9.0 |
| Language | C# (.NET) | 14.0 |
| Language | Java | 21 LTS |
| Language | TypeScript | 5.x |
| Framework | .NET | 10 LTS |
| Framework | Spring Boot | 3.5.x |
| ORM / Mapper | MyBatis | 3.5.x |
| Frontend | React | 19.x |
| Runtime | Node.js | 24 LTS |
| Build Tool | Gradle | 8.14.x |
| Database | Microsoft SQL Server | TBD |
| Database Tool | DBeaver Community | TBD |
| Virtual PLC | OpenPLC | TBD |
| Communication | NModbus | 3.x |
| Protocol | Modbus TCP | TCP/IP |
| Protocol | OPC UA | Planned |
| API | REST API | HTTP / JSON |
| Real-time | WebSocket | Planned |
| Container | Docker | Planned |
| Version Control | Git | 2.x |
| Repository | GitHub | Free Plan |

> TBD: To Be Determined
>
> Versions are subject to change depending on compatibility.

## System Architecture

```mermaid
flowchart TD
    A[Unity Virtual Equipment] <--> B[OpenPLC]
    B <-->|Modbus TCP| C[C# IO Server]
    C <-->|REST API| D[Spring Boot MES Server]
    D <-->|MyBatis / JDBC| E[(MSSQL)]
    D <-->|REST API| F[C# WinForms Client]
    D <-->|REST API| G[React Web Dashboard]
    D <-->|WebSocket| H[Unity Digital Twin]
```

## Manufacturing Process

| Operation | Process |
|---|---|
| OP010 | Material Input |
| OP020 | Cell Stacking |
| OP030 | Welding |
| OP040 | Quality Inspection |
| OP050 | Label Printing |
| OP060 | Product Unloading |

## Development Roadmap

- [ ] Phase 01 - Virtual Equipment
- [ ] Phase 02 - PLC Simulation
- [ ] Phase 03 - IO Server
- [ ] Phase 04 - Database Design
- [ ] Phase 05 - MES Backend
- [ ] Phase 06 - MES Desktop Client
- [ ] Phase 07 - Web Dashboard
- [ ] Phase 08 - Digital Twin Integration
- [ ] Phase 09 - Testing and Documentation

## Project Structure

```text
SmartFactory/
├── Simulator.Unity/
├── PLC/
├── IO.Server/
├── MES.Server/
├── MES.Client/
├── MES.Web/
├── Database/
├── Documents/
└── README.md
```

## License and Third-Party Assets

This project is developed for personal learning and
portfolio purposes.

Third-party assets are subject to their respective licenses.
Unity Asset Store assets are not redistributed through
this repository.

## Project Status

In Development
