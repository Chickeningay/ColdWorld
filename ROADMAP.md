# Roadmap

Based on the game blueprint and the current state of the code (as of 2026-12-15).
Each task is meant to be small enough to finish and test in one sitting. Each phase ends with a check that proves it works.

Legend: `[ ]` to do · **Decide:** a design question to settle before or during that task

---

## Phase 0 — Groundwork

These are problems in the current code that later systems would be built on top of. Fixing them first keeps them from spreading.

- [x] **0.1 Ground plane.** Use one Plane as the ground: put it on the `Ground` layer with Position Y = 0.5, and disable or remove the `GroundGen` object. The bottom row of blocks then sits at y = 1, which matches `BFS`'s `y <= 0` floor rule. (`Builder` already snaps ground placement correctly for this.)
  - Done when: aiming at the plane shows the preview, and a block placed on it has `transform.position.y == 1`, resting flush on the surface.
- [x] **0.2 Stale raycast targets.** `raycaster` keeps the last hit when a ray misses. Clear `rayHitPos` and `removeHitPos` on a miss.
  - Done when: looking at the sky in delete mode and clicking does nothing.
- [x] **0.3 Preview with no target.** Hide the preview block when there's nothing valid to aim at, instead of moving it to the world origin.
- [x] **0.4 Preview z-fighting.** Make the transparent preview stop flickering against the block it overlaps, for example by scaling it to 1.01 or adjusting its render queue or offset.
- [x] **0.6 Material leak.** `Builder.Update` creates a new material instance every frame. Cache the preview materials, or use a `MaterialPropertyBlock`.
- [x] **0.7 Lookup caching.** Look up `FindAction("Player/Digits")` and the repeated `GetComponent<raycaster>()` calls once in `Start`.
- [x] *(optional)* **0.8** Refund the block when a generator destroys itself.

**Phase check:** place and delete blocks, switch between all the tools, and look at the sky. Nothing throws, flickers, or deletes the wrong block.

---

## Phase 1 — Base identification

- [x] **1.1 BFS returns cells.** Have one exploration function return both the visited cells and whether the space is enclosed. `IsEnclosed` becomes a wrapper around it.
- [x] **1.2 Range semantics.**
  - **Decide:** keep the current box limit (±N cells on each axis from the generator), or limit by path length (BFS depth)? With a path-length limit, a long hallway can end a base early. With the box limit, it can't.
- [x] **1.3 Generator stores its base.** Keep the cell set on the generator and expose it read-only.
- [x] **1.4 BaseManager.** A registry with generator → cells and a lookup from cell → base.
- [x] **1.5 Invalidation.**
  - Recalculate when a metal block is placed or removed. `Builder` already calls `Refresh()` for this.
  - Unregister in `OnDestroy`.
  - Add an explicit `Shutdown()`.
- [x] **1.6 Several generators in one room.**
  - **Decide:** merge them into one base, reject the second generator, or allow overlapping bases?
- [x] **1.7 Debug view.** Draw base cells with gizmos when the generator is selected.
- [ ] *(later optimisation)* **1.8** Only refresh generators whose base touches the changed cell, not every generator.

**Phase check, all must pass:**
- An L-shaped room.
- Two rooms joined by a one-wide hallway form one base.
- A room with a hole at floor level is rejected.
- Removing a wall makes the generator explode.
- Placing a block inside a room shrinks the base by one cell.
- A room larger than the range is rejected.

---

## Phase 2 — Electricity and wiring

- [x] **2.1 PowerReceiver.** Holds `connectedGenerator` and `IsPowered`, and raises powered/unpowered events.
- [x] **2.2 Generator side.** A `connectedDevices` list with `Connect`/`Disconnect`. `Shutdown()` notifies every device.
- [x] **2.3 Generator lifecycle.** Shut down when destroyed or exploded. Shut down when the base becomes invalid.
- [x] **2.4 Device lifecycle.** A destroyed device removes itself from its generator's list.
- [ ] **2.5 WireTool interaction.**
  - A new tool slot with states: idle → generator chosen → device chosen → validate → connect.
  - Add a cancel input.
- [ ] **2.6 Validation rules.**
  - The start must be an operational generator.
  - The target must have a `PowerReceiver` and not be connected already.
  - **Decide:** should both ends have to be in the same base? Should there be a maximum wire length?
- [x] **2.7 WireConnection visuals.** A `LineRenderer` between the two ends, removed when either end disappears.
- [ ] **2.8 Migrate LightScript.**
  - Emission comes from `PowerReceiver` instead of distance to the nearest generator.
  - Remove the `placedLights` refresh loops from `Builder` and `GeneratorScript`.

**Phase check:**
- Wire a light and see the cable.
- Delete or shut down the generator: the light goes off and the cable disappears.
- Delete the light: the generator's list shrinks.

*Deferred:* power capacity and overload, removing single cables, rewiring.

---

## Phase 3 — Heat

A generator's whole zone is heated while a furnace is wired to it. There is no oxygen in the game, and heat needs no BFS of its own.

- [ ] **3.1 Furnace block.** A `Furnace` block type, a `PowerConnector` on its prefab, a tool slot, and `WireDraw` accepting it as a device.
- [ ] **3.2 Generator heat.** A generator has heat while at least one furnace is in `connectedBlocks`.
- [ ] **3.3 `IsHeated(cell)` in BaseManager.** True if any generator with heat has the cell in its zone. Check all generators, because zones can overlap.
- [ ] **3.4 Dirt floor.**
  - While a base is heated, cover its floor with dirt blocks. Plants go on the dirt.
  - Update it when a furnace is wired or removed, when the zone changes, and when the generator is destroyed.
  - **Decide:** what happens to plants when the heat goes out?

**Phase check:** wiring a furnace turns the whole base floor to dirt. Removing the furnace or breaking a wall turns it back. Adding or removing a wall updates the floor straight away.

---

## Phase 4 — Agriculture and inventory

- [ ] **4.1 Growth model.**
  - **Decide:** advance growth by sleeping (the blueprint leans this way) or by a timer?
  - If sleep, build a minimal "advance day" action now and extend it in Phase 5.
- [ ] **4.2 Inventory.**
  - A count per resource type, with `Add`, `TryRemove` and a changed event.
  - Simple UI text.
- [ ] **4.3 Construction costs.** Charge metal from the inventory instead of `BlockReserve`.
- [ ] **4.4 Planting.** Plants can only be placed on the dirt floor from 3.4.
- [ ] **4.5 Plant script.** One prefab for every plant type, told apart by colour for now. Holds the type, the growth level, and whether it has heat and light.
- [ ] **4.6 Light requirement.**
  - Raycast from the plant to each powered light within range.
  - Use layer masks so the player never blocks the ray and walls always do.
- [ ] **4.7 Heat requirement.** `BaseManager.IsHeated(cell)` for the plant's cell.
- [ ] **4.8 Recheck triggers.** Recheck when:
  - A plant is placed.
  - A light gains or loses power, or is destroyed.
  - A base gains or loses heat.
  - A wall changes.
  - Don't recheck every frame.
- [ ] **4.9 Growth stages.** Model or visual changes per stage.
- [ ] **4.10 Harvest.**
  - Interact with the plant: the fruit model disappears and the inventory goes up.
  - The plant starts regrowing.
- [ ] **4.11 First plant set.** A food plant, plus one or two that give other things you need (for example furnace fuel).

**Phase check:** plant a crop, meet its requirements, grow it, harvest it and see the inventory change. Remove one requirement and growth stops.

---

## Phase 5 — Survival loop

- [ ] **5.1 Player stats.** Hunger, with UI.
- [ ] **5.2 Player warmth.**
  - **Decide:** does the player get cold outside and warm up in a heated base, or is heat only for plants?
- [ ] **5.3 Eating.** Eat food from the inventory.
- [ ] **5.4 Sleep and days.**
  - Sleeping in a bed advances the day.
  - This triggers growth, consumption and a daily-event hook.
- [ ] **5.5 Fail state.** Death, and restarting the day or the game.
- [ ] **5.6 Resource nodes.**
  - Scrap, uranium, dirt and seed spots outside.
  - Digging with a shovel yields resources without changing the terrain.
- [ ] **5.7 Generator fuel.** Uranium consumption, deferred in the blueprint.
- [ ] **5.8 Furnace.**
  - It heats the base (Phase 3).
  - **Decide:** does it do anything else (scrap → metal, cooking), its cost, and whether it's in the starting shelter.
- [ ] **5.9 Starting shelter.** A pre-built room containing:
  - A weak generator and a dim light.
  - Starting food.

**Phase check:** start the game, leave the shelter, gather resources, expand the base, sleep through several days, and either survive or fail for understandable reasons.

---

## Phase 6 — Content and polish

- [ ] **6.1** Difficulty curve across the days: demands, scarcity, events.
- [ ] **6.2** Base computer: transmissions and lore.
- [ ] **6.3** Trader visits.
- [ ] **6.4** Story events and the ending, which may depend on what the player built.
- [ ] **6.5** Feedback: generator explosion VFX and audio, and UI polish.
- [ ] **6.6** Performance pass: BFS cost on large bases, and how often recalculation runs.
  - **Decide:** is save/load needed for a 5–10 day game?
- [ ] **6.7 Tool selection guard** (was 0.5). Number keys with no tool assigned (currently 0 and 6–9) index outside `prefabs`/`mats` and throw. Ignore them once the list of placeable objects is final.

---

## Open decisions (collected)

| # | Question | Needed by |
|---|----------|-----------|
| 1.2 | Range as a box limit or as path length | Phase 1 |
| 1.6 | Several generators in one enclosure | Phase 1 |
| 2.6 | Same-base rule and maximum wire length | Phase 2 |
| 3.4 | What happens to plants when the heat goes out | Phase 3 |
| 4.1 | Growth by sleep or by timer | Phase 4 |
| 5.2 | Player warmth | Phase 5 |
| 5.8 | Furnace role and availability | Phase 5 |
| 6.6 | Save/load | Phase 6 |
