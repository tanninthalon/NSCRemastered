# Room Content Assets

- Main registered gameplay data currently includes `ForensicRoom`, `LabRoom`, and `OrganHubContent` in `MainScene`.
- Additional authored `RoomData` assets include `CentrifugeRoom`, `ElectrophoresisRoom`, `Histology`, `MicroscopeRoom`, `OrganInvestigationRoom`, `SpectrometerRoom`, and `XrayRoom`.
- An authored `RoomData` asset does not become loadable through the manager until it is registered or opened through a supported direct-prefab path.
- Room IDs are case-sensitive string keys in practice and must match controllers and callers exactly.
