# Collection Tag Sync

Collection Tag Sync is a third-party Jellyfin server plugin for explicit,
policy-driven synchronization between direct Movie and Series tags and
collection memberships.

[Download the latest stable release](https://github.com/darvilp/jellyfin-plugin-collection-tag-sync/releases/latest)
or [install from the Jellyfin catalog](#installation).

## Implemented server capabilities

- Explicit Tag to Collection and Collection to Tag mappings
- Many-to-many relationships using target groups and OR aggregation
- Additive and Authoritative reconciliation policies
- Multi-hop propagation through an acyclic mapping graph
- Near-real-time synchronization backed by Full Reconcile
- Persistent reusable run-once groups with independent preview and execution
- GUID-backed collection picker and independent Add New workflow
- Thin administrator UI over the server-validated configuration and operation APIs

The plugin will not automatically convert every Jellyfin tag into a collection.

## Compatibility

Version `0.3.2.0` targets Jellyfin 12.0.0 and .NET 10. Testing used a
disposable server. Upgrading Jellyfin itself from 10.11 to 12 remains
unverified. See the
[Jellyfin 12 migration and handoff](docs/compatibility/jellyfin-12.md).

Jellyfin 10.11/.NET 9 source is preserved on
[legacy/jellyfin-10.11](https://github.com/darvilp/jellyfin-plugin-collection-tag-sync/tree/legacy/jellyfin-10.11).
Existing release ZIPs and catalog entries remain unchanged.

## Installation

Version 0.3.2.0 targets Jellyfin 12.0.0 (`targetAbi` 12.0.0.0).
Jellyfin 10.11 users should keep version 0.2.0.0 from the same catalog. In the Jellyfin
administrator dashboard:

1. Open **Plugins → Repositories**.
2. Add `Collection Tag Sync` with this repository URL:

   ```text
   https://raw.githubusercontent.com/darvilp/jellyfin-plugin-collection-tag-sync/manifest/manifest.json
   ```

3. Open **Catalog**, select **Collection Tag Sync**, and install version
   `0.3.2.0` on Jellyfin 12.
4. Restart Jellyfin when prompted.
5. Open **Dashboard → Plugins → Collection Tag Sync** to configure mappings or
   run one-time operations.

Back up Jellyfin's configuration and data before installing or upgrading.
Uninstalling the plugin does not undo tag or collection metadata it previously
synchronized. See the [release notes](docs/releases/v0.3.2.0.md)
for compatibility and known limitations.

## Documentation

- [Domain glossary](CONTEXT.md)
- [Design specification](docs/DESIGN.md)
- [Development plan](docs/PLAN.md)
- [Local development](docs/DEVELOPMENT.md)
- [Testing strategy](docs/TESTING.md)
- [Packaging and release plan](docs/RELEASE.md)
- [Jellyfin 10.11.11 compatibility](docs/compatibility/jellyfin-10.11.11.md)
- [Architectural decision records](docs/adr/)
- [Upstream references](docs/REFERENCES.md)

## Development

The target-ABI integration spike and V1 implementation are complete. Ongoing
work follows the test-first workflow and phased plan in
[docs/PLAN.md](docs/PLAN.md).

## License

Collection Tag Sync is licensed under the
[GNU General Public License v3.0 only](LICENSE).

Jellyfin is a trademark of its respective owner. This project is independent
and is not affiliated with or endorsed by the Jellyfin project.
