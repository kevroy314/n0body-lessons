# 2D PM-Gravity Emergent Planet Simulation

### Requirements & Design Document

## 1. Project Goals

### Primary Goals

* **Purely 2D simulation**
* **Gravity computed via Poisson-based Particle Mesh (PM)**
* **Emergent gameplay** driven by materials, weapons, and player actions
* **Real-time performance**
* **Stable circular / elliptical orbits**
* **Destructible planets** with atmosphere and water stripping
* **Conservation-aware** (mass, momentum, angular momentum prioritized; energy approximately conserved)

### Explicit Non-Goals

* Exact physical realism
* Full Navier–Stokes fluids
* Full 3D simulation
* Exact energy conservation (controlled dissipation is allowed)

---

## 2. Core Design Philosophy

> **Conserve what players notice.**
> Break what they don’t.

Players notice:

* Mass loss (oceans stripped, atmospheres gone)
* Orbital stability
* Momentum transfer in explosions

They usually do **not** notice:

* Microscopic energy drift
* Small-scale turbulence inaccuracies
* Viscous damping artifacts

Therefore:

* Gravity and bulk motion are conservative and symplectic
* Environmental materials are conservative in **mass and momentum**
* Dissipation is explicit, controlled, and tunable

---

## 3. World Representation (2D Only)

### 3.1 Global Grid

A uniform 2D grid covering the active playfield.

Resolution example:

* MVP: `512 × 512`
* Comfortable: `1024 × 1024`
* Upper bound (desktop GPUs): `2048 × 2048`

All major fields live here.

---

## 4. Fields and State Variables

### 4.1 Gravity & Mass Fields

| Field | Type    | Description             |
| ----- | ------- | ----------------------- |
| `rho` | scalar  | Total mass density      |
| `phi` | scalar  | Gravitational potential |
| `g`   | vector2 | Gravity field (`-∇phi`) |

Mass contributors:

* Solid (rock)
* Water
* Gas (optional: scaled contribution)
* Optional macro bodies (deposited into grid)

---

### 4.2 Environmental Material Fields

Each material is represented by **density + momentum**, not velocity.

#### Per-material fields:

| Field             | Type    |
| ----------------- | ------- |
| `ρ_m`             | scalar  |
| `m_m = ρ_m * u_m` | vector2 |

Materials:

* Rock (solid)
* Water (liquid)
* Gas (atmosphere)
* Optional granular debris

This choice is **critical** for conservation.

---

### 4.3 Planet Geometry

Planets are **implicit**, not particle-based.

Two supported representations:

#### Option A (Simpler)

* `rock_density > threshold` defines solid
* Surface = density isoline

#### Option B (Preferred)

* Signed Distance Field `S(x,y)`

  * `S < 0` inside planet
  * `S = 0` surface
* Render surface via marching squares

SDF allows:

* Clean craters
* Stable erosion
* Easy collision normals

---

## 5. Gravity Solver (PM)

### 5.1 Poisson Solve

Solve:

```
∇²φ = C * ρ
```

Options:

* FFT-based Poisson (fast, periodic)
* Iterative Jacobi / Multigrid (non-periodic, slower)

**Requirements**

* Symmetric stencil
* Central differences
* Same kernel for deposition and sampling

---

### 5.2 Gravity Field

```
g = -∇φ
```

Used by:

* Material momentum updates
* Macro bodies / debris
* Escape conditions for gas/water

---

## 6. Transport & Conservation

### 6.1 Conservative Transport (Core Rule)

All materials move via **flux-based finite-volume updates**:

```
ρ^{t+1} = ρ^t - Δt * ∇·(ρu)
m^{t+1} = m^t - Δt * ∇·(m ⊗ u) + ρgΔt
```

Benefits:

* Exact mass conservation (up to FP error)
* Good momentum conservation
* Angular momentum preserved if stencils are symmetric

---

### 6.2 Why Not Pure CA

CA-style swaps:

* Violate momentum
* Inject/remove energy
* Destroy orbital stability

CA **rules may exist only as modifiers** to fluxes (e.g., viscosity, yield thresholds).

---

## 7. Gravity + Time Integration

### 7.1 Leapfrog Integration (Mandatory)

For any discrete body or tracked centroid:

```
v += 0.5*g(x)*dt
x += v*dt
recompute g
v += 0.5*g(x)*dt
```

This applies to:

* Macro debris
* Player-controlled objects
* Optional rigid planetary cores

PM gravity **does not replace this**.

---

## 8. Atmosphere & Water Stripping

### 8.1 Atmosphere

* Gas density field
* Conservative advection
* Light coupling to gravity
* Escape condition:

  ```
  if |m|/ρ + T > escape_threshold(|g|)
  ```

Escaping gas:

* Becomes free gas field
* Or is removed via boundary sinks

---

### 8.2 Water

* Liquid density field
* Settles along local gravity direction
* Converts to gas under heat
* Splash/eject via momentum injection

Water stripping emerges naturally from:

* Gravity weakening
* Heating
* Momentum injection

---

## 9. Weapons & Interactions

Weapons act as **field modifiers**, not special cases.

They may:

* Remove rock density
* Inject momentum
* Add heat
* Convert phases
* Locally weaken gravity (optional gameplay rule)

Everything else follows from simulation rules.

---

## 10. Optional Particles (Debris Only)

Particles are **not required**, but useful for:

* Large chunks
* Visual debris
* Player-visible orbiting fragments

Particles:

* Carry mass + momentum
* Deposited into PM grid
* Integrated with leapfrog
* May convert back into fields on impact

Particle count stays low.

---

## 11. Performance Strategy

### Fixed-Cost Components

* Poisson solve: O(grid)
* Field advection: O(grid)

### Scalable Components

* Materials: number of fields
* Optional sparse refinement near impacts
* Substepping only when |g| is large

### Avoid

* Full 3D grids
* Per-cell branching chaos
* Particle-heavy planets

---

## 12. What This Design Guarantees

| Quantity         | Status                  |
| ---------------- | ----------------------- |
| Mass             | Conserved               |
| Linear Momentum  | Conserved (up to FP)    |
| Angular Momentum | Approximately conserved |
| Orbital Energy   | Bounded drift           |
| Emergence        | Strong                  |
| Performance      | Predictable             |

---

## 13. What Is Intentionally Relaxed

* Exact energy conservation
* Microscopic reversibility
* Perfect fluid realism

These are replaced with **tunable dissipation knobs**.

---

## 14. Minimal MVP Scope

1. Single planet
2. Rock + gas fields
3. Poisson gravity
4. Leapfrog macro debris
5. Atmosphere stripping weapon
6. Marching squares rendering

From there:

* Add water
* Add multiple bodies
* Add player assets
* Add stratified materials

---

## 15. Final Design Summary

> **PM gravity handles long-range structure.**
> **Fields handle mass and materials.**
> **Leapfrog protects orbits.**
> **CA flavor lives inside conservative transport.**

This is the **smallest architecture** that:

* feels like physics
* scales
* supports emergence
* doesn’t fight conservation every frame
