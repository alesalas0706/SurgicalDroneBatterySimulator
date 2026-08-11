# ExamenFinal_BateriaDron

A Windows Forms desktop application built in C# that simulates the battery charge and discharge cycle of a surgical drone used for transporting critical medical supplies in a hospital environment.

---

## Author

**Alejandro Salas León**  
Computer Engineering Student — 4th Semester

---

## Language & Technology

- **Language:** C#
- **Framework:** .NET Framework
- **UI:** Windows Forms (WinForms)
- **IDE:** Visual Studio

---

## Purpose

This project was developed as a final exam exercise for a Programming course in the Computer Engineering program. The goal was to demonstrate understanding of the following concepts:

- Object-oriented programming with layered architecture (Model + UI separation)
- Event-driven programming using Windows Forms
- Business rule enforcement through a domain model class
- Dynamic GUI reactions based on application state
- Input validation using `double.TryParse` and exception handling with `try-catch`

---

## What the Application Does

The application simulates the battery management system of a surgical drone (LiPo battery) used by a hospital's electromedicine department. It allows the user to interactively consume and recharge the battery while enforcing a set of safety rules.

### Core Features

**1. Battery Display**  
The current battery level is shown on screen as a percentage with one decimal place (e.g. `85.0 %`), updated in real time after every operation.

**2. Energy Consumption (Flight Simulation)**  
The user enters a percentage value and clicks *Consumir Energía* to simulate a drone flight. The application subtracts that amount from the current battery level.

**3. Battery Recharge (Base Station)**  
The user enters a percentage value and clicks *Recargar Batería* to simulate charging at the base station. The battery level increases but is automatically capped at 100% — it can never exceed the maximum capacity.

**4. Critical Reserve Alert (< 20%)**  
If the battery level drops below 20%, the interface reacts automatically:
- The battery label text turns **dark red**
- The form background turns **orange/moccasin**

When the battery is recharged back to 20% or above, the interface restores its default colors (black text, standard gray background).

**5. Over-Consumption Protection**  
If the user tries to consume more energy than what is currently available in the battery, the operation is blocked and a critical alert is shown:

> *"¡Alerta! No hay suficiente carga en la batería para completar este vuelo de emergencia."*

The alert is displayed using a `MessageBox` with a Stop icon and the title *"Peligro: Batería Agotada"*. The battery level remains unchanged.

**6. Input Validation**  
All user inputs are validated using `double.TryParse` with `InvariantCulture` support, so values like `85.0` or `100.0` are accepted regardless of the system's regional settings. Negative numbers, zero, and non-numeric inputs are rejected with a warning message.

---

## Project Structure

```
ExamenFinal_BateriaDron/
│
├── BateriaDron.cs       # Domain model — battery logic (consume, recharge, get charge)
└── Form1.cs             # UI layer — event handlers, input validation, screen sync
```

### BateriaDron.cs (Model)
Contains all the business logic:
- `ObtenerCarga()` — returns the current battery level
- `ConsumirEnergia(double cantidad)` — subtracts energy, returns `false` if insufficient charge
- `RecargarBateria(double cantidad)` — adds energy, caps at 100%

### Form1.cs (View)
Contains all the interface logic:
- `btnConsumir_Click` — handles the consume button event
- `btnRecargar_Click` — handles the recharge button event
- `SincronizarPantalla()` — updates the label, colors and visual state after every action

---

## Test Scenario (PRU-DRON-001)

| Step | Action | Input | Expected Result |
|------|--------|-------|-----------------|
| 1 | App starts | — | Shows `100.0 %`, black text, gray background |
| 2 | Consume energy | 85.0 | Drops to `15.0 %`, text turns dark red, background turns orange |
| 3 | Consume energy | 20.0 | Operation blocked, MessageBox with Stop icon displayed |
| 4 | Recharge battery | 30.0 | Rises to `45.0 %`, colors restored to default |
| 5 | Recharge battery | 100.0 | Capped at `100.0 %`, does not exceed maximum |
