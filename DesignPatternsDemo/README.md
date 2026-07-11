# Design Patterns Demo

A console application demonstrating 6 classic design patterns in C#/.NET 9, each showing a **bad** (violates SOLID) and **good** (follows SOLID) implementation.

## Tech Stack

- **Framework:** .NET 9.0 (Console App)
- **Language:** C# with nullable reference types

## Project Structure

```
DesignPatternsDemo/
├── DesignPatternsDemo.csproj
├── Program.cs
└── Patterns/
    ├── Singleton/
    │   ├── BadSingleton.cs
    │   ├── GoodSingleton.cs
    │   └── SingletonDemo.cs
    ├── Factory/
    │   ├── BadFactory.cs
    │   ├── GoodFactory.cs
    │   └── FactoryDemo.cs
    ├── Strategy/
    │   ├── BadStrategy.cs
    │   ├── GoodStrategy.cs
    │   └── StrategyDemo.cs
    ├── Observer/
    │   ├── BadObserver.cs
    │   ├── GoodObserver.cs
    │   └── ObserverDemo.cs
    ├── Decorator/
    │   ├── BadDecorator.cs
    │   ├── GoodDecorator.cs
    │   └── DecoratorDemo.cs
    └── Adapter/
        ├── BadAdapter.cs
        ├── GoodAdapter.cs
        └── AdapterDemo.cs
```

## Patterns

### 1. Singleton
| Bad | Good |
|-----|------|
| Manual null check, not thread-safe | `Lazy<T>` for guaranteed thread-safety |
| Race conditions under concurrent access | Sealed class prevents inheritance |

**Key takeaway:** Use `Lazy<T>` or `LazyInitializer` for thread-safe singletons.

### 2. Factory
| Bad | Good |
|-----|------|
| Hardcoded switch/case in creator | Registry pattern with `IVehicleFactory` |
| Adding vehicle = modifying creator (OCP violation) | New vehicles registered without touching existing code |

**Key takeaway:** Factory pattern enables Open/Closed Principle.

### 3. Strategy
| Bad | Good |
|-----|------|
| Algorithm selection via string parameter | `ISortStrategy` interface with swappable implementations |
| Adding algorithm = modifying class | New strategies added independently |

**Key takeaway:** Strategy pattern enables runtime behavior changes without inheritance hierarchies.

### 4. Observer
| Bad | Good |
|-----|------|
| `Action<T>` delegate, client wires handlers | `IObserver<T>` / `ISubject<T>` interfaces |
| Adding observer type requires knowing the subject | Observers can subscribe/unsubscribe dynamically |

**Key takeaway:** Observer decouples subject from observers, enabling loose coupling.

### 5. Decorator
| Bad | Good |
|-----|------|
| Inheritance chain: `CoffeeWithMilkAndSugarAndWhippedCream` | Composable decorators at runtime |
| N toppings = 2^N classes (class explosion) | N toppings = N+1 classes |

**Key takeaway:** Decorator adds behavior via composition, not inheritance.

### 6. Adapter
| Bad | Good |
|-----|------|
| Client manually converts between interfaces | `PaymentAdapter` wraps incompatible interface |
| Client coupled to external format (XML) | Client only knows `IPaymentProcessor` |

**Key takeaway:** Adapter lets incompatible interfaces work together without modifying either.

## Running

```bash
cd DesignPatternsDemo
dotnet run
```

## Output

Each pattern prints:
1. **Bad implementation** - shows the problem (tight coupling, OCP violation, etc.)
2. **Good implementation** - shows the solution (loose coupling, extensibility)
3. **Key takeaway** - explains why the pattern matters
