/*
PART 1: THEORY QUESTIONS

Q1: What is a generic class? Why use generics?
--------------------------------------------------------------------------------
A generic class is a blueprint that works with any data type using a placeholder (e.g., Class<T>).
We use generics for: Type Safety (compile-time checks), Code Reusability, and Performance (no boxing/unboxing).

Q3: What are multiple type parameters?
--------------------------------------------------------------------------------
They allow a class/method to accept more than one generic type placeholder (e.g., <TKey, TValue>), 
used when operating on multiple distinct types together.

Q4: What is a generic method?
--------------------------------------------------------------------------------
A method defined with its own type parameter (e.g., void Swap<T>(ref T a, ref T b)), 
allowing it to process different types independently of the class type.

Q6: What is a generic interface?
--------------------------------------------------------------------------------
An interface defined with type parameters (e.g., IRepository<T>), defining a strongly-typed 
contract for implementing classes without using 'object' casting.

Q7: What is the 'struct' constraint?
--------------------------------------------------------------------------------
Restricts the type argument to non-nullable value types only (e.g., int, double, DateTime).

Q8: What is the 'class' constraint?
--------------------------------------------------------------------------------
Restricts the type argument to reference types only (e.g., class, interface, delegate, string).

Q9: What is the 'new()' constraint?
--------------------------------------------------------------------------------
Requires the type argument to have a public parameterless constructor so it can be instantiated via `new T()`.

Q10: What is the interface constraint?
--------------------------------------------------------------------------------
Restricts the type argument to only types that implement a specific interface.

Q11: What is the base class constraint?
--------------------------------------------------------------------------------
Restricts the type argument to a specific base class or types derived from it.

Q12: How do you apply multiple constraints?
--------------------------------------------------------------------------------
By chaining them after `where T :`, starting with class/struct/base class, then interfaces, and placing `new()` last.

Q13: What does the 'default' keyword do in generics?
--------------------------------------------------------------------------------
Returns the default value of type T: `null` for reference types, and 0/false/empty memory for value types.

Q15: What is covariance? Explain the 'out' keyword.
--------------------------------------------------------------------------------
Covariance allows using a more derived type than specified. The `out` keyword restricts T to output positions (return types).

Q16: What is contravariance? Explain the 'in' keyword.
--------------------------------------------------------------------------------
Contravariance allows using a more generic (base) type than specified. The `in` keyword restricts T to input positions (parameters).

Q17: What is the difference between covariance and contravariance?
--------------------------------------------------------------------------------
Covariance (`out`) is for Output (returns derived type), while Contravariance (`in`) is for Input (accepts base type).

Q18: How do static members work in generic types?
--------------------------------------------------------------------------------
Static members are separate and distinct for each unique closed generic type combination (e.g., Class<int> vs Class<string>).

Q19: How can you inherit from a generic class?
--------------------------------------------------------------------------------
1. Supply a concrete type: `class IntList : BaseList<int>`
2. Keep it generic: `class DerivedList<T> : BaseList<T>`
*/

using System;
using System.Collections;
using System.Collections.Generic;

// PART 2: CODE QUESTIONS

// Q2: Generic Class Container<T>
public class Container<T>
{
    private T _item;

    public void Add(T item)
    {
        _item = item;
    }

    public T Get()
    {
        return _item;
    }
}

// Q3: Multiple Type Parameters Pair<TKey, TValue>
public class Pair<TKey, TValue>
{
    public TKey Key { get; set; }
    public TValue Value { get; set; }

    public Pair(TKey key, TValue value)
    {
        Key = key;
        Value = value;
    }
}

// Q6: Generic Interface IRepository<T>
public interface IRepository<T>
{
    void Add(T item);
    T GetById(int id);
    IEnumerable<T> GetAll();
}

// Q7: 'struct' Constraint Example
public class ValueTypeContainer<T> where T : struct
{
    public T Value { get; set; }
}

// Q8: 'class' Constraint Example
public class ReferenceTypeContainer<T> where T : class
{
    public T Instance { get; set; }
}

// Q9: 'new()' Constraint Example
public class Factory<T> where T : new()
{
    public T CreateInstance()
    {
        return new T();
    }
}

// Q10: Interface Constraint Example
public class PrintableContainer<T> where T : IFormattable
{
    public void FormatAndPrint(T item, string format)
    {
        Console.WriteLine(item.ToString(format, null));
    }
}

// Q11: Base Class Constraint Example
public class Animal { public string Name { get; set; } }
public class Dog : Animal { }

public class AnimalShelter<T> where T : Animal
{
    public void DisplayName(T animal)
    {
        Console.WriteLine(animal.Name);
    }
}

// Q12: Multiple Constraints Example
public class AdvancedManager<T> where T : Animal, IComparable<T>, new()
{
    public T CreateAndCompare(T existingItem)
    {
        T newItem = new T();
        if (newItem.CompareTo(existingItem) > 0)
        {
            return newItem;
        }
        return existingItem;
    }
}

// Q14: SafeList<T> returning default on invalid index
public class SafeList<T>
{
    private List<T> _items = new List<T>();

    public void Add(T item)
    {
        _items.Add(item);
    }

    public T Get(int index)
    {
        if (index < 0 || index >= _items.Count)
        {
            return default;
        }
        return _items[index];
    }
}

// Q20: Complete Exercise - Generic Cache<TKey, TValue> with Expiration
public class CacheItem<TValue>
{
    public TValue Value { get; }
    public DateTime ExpirationTime { get; }

    public CacheItem(TValue value, TimeSpan ttl)
    {
        Value = value;
        ExpirationTime = DateTime.UtcNow.Add(ttl);
    }

    public bool IsExpired => DateTime.UtcNow > ExpirationTime;
}

public class Cache<TKey, TValue>
{
    private readonly Dictionary<TKey, CacheItem<TValue>> _storage = new Dictionary<TKey, CacheItem<TValue>>();

    public void Add(TKey key, TValue value, TimeSpan ttl)
    {
        _storage[key] = new CacheItem<TValue>(value, ttl);
    }

    public TValue Get(TKey key)
    {
        if (_storage.TryGetValue(key, out var item))
        {
            if (!item.IsExpired)
            {
                return item.Value;
            }
            _storage.Remove(key);
        }
        return default;
    }

    public bool Contains(TKey key)
    {
        if (_storage.TryGetValue(key, out var item))
        {
            if (!item.IsExpired)
            {
                return true;
            }
            _storage.Remove(key);
        }
        return false;
    }

    public bool Remove(TKey key)
    {
        return _storage.Remove(key);
    }
}

// Helper Class containing static Generic Methods
public static class GenericMethods
{
    // Q4: Generic Swap<T> Method
    public static void Swap<T>(ref T a, ref T b)
    {
        T temp = a;
        a = b;
        b = temp;
    }

    // Q5: Generic FindMax<T> Method
    public static T FindMax<T>(T a, T b) where T : IComparable<T>
    {
        return a.CompareTo(b) > 0 ? a : b;
    }
}

// Program Execution Block
public class Program
{
    public static void Main(string[] args)
    {
        // Demonstration of Q4: Swap
        int x = 10, y = 20;
        GenericMethods.Swap(ref x, ref y);
        Console.WriteLine($"Q4 - Swap: x = {x}, y = {y}");

        // Demonstration of Q5: FindMax
        int maxVal = GenericMethods.FindMax(15, 42);
        Console.WriteLine($"Q5 - FindMax: {maxVal}");

        // Demonstration of Q14: SafeList
        SafeList<string> list = new SafeList<string>();
        list.Add("Hello");
        Console.WriteLine($"Q14 - Valid Index: {list.Get(0)}");
        Console.WriteLine($"Q14 - Invalid Index: '{list.Get(5)}'");

        // Demonstration of Q20: Cache
        Cache<string, string> cache = new Cache<string, string>();
        cache.Add("session_token", "ABC123XYZ", TimeSpan.FromSeconds(2));

        Console.WriteLine($"Q20 - Contains before expiry: {cache.Contains("session_token")}");
        Console.WriteLine($"Q20 - Get before expiry: {cache.Get("session_token")}");

        System.Threading.Thread.Sleep(2500);

        Console.WriteLine($"Q20 - Contains after expiry: {cache.Contains("session_token")}");
        Console.WriteLine($"Q20 - Get after expiry: '{cache.Get("session_token")}'");
    }
}

// RESEARCH: COVARIANCE & CONTRAVARIANCE (WANTED FROM ENG\ HOSSAM)
/*
1. Covariance (`out`):
--------------------------------------------------------------------------------
- Meaning: Allows returning a more derived type (child) when a base type (parent) is expected.
- Restricted Position: Output positions only (Return types).
- Explanation: If a class promises to PRODUCE a `Dog`, anyone expecting an `Animal` 
  can safely consume it, because every Dog IS an Animal.

Example:
public interface IProducer<out T>
{
    T Produce();
}
public class DogProducer : IProducer<Dog>
{
    public Dog Produce() => new Dog();
}
// Usage: IProducer<Animal> producer = new DogProducer(); // Safe via 'out'


2. Contravariance (`in`):
--------------------------------------------------------------------------------
- Meaning: Allows using a base type handler when a derived type handler is expected.
- Restricted Position: Input positions only (Method parameters).
- Explanation: If a class knows how to PROCESS any `Animal`, it can safely process 
  a `Dog`, because a Dog has all the properties of an Animal.

Example:
public interface IConsumer<in T>
{
    void Consume(T item);
}
public class AnimalConsumer : IConsumer<Animal>
{
    public void Consume(Animal item) => Console.WriteLine(item.Name);
}
// Usage: IConsumer<Dog> consumer = new AnimalConsumer(); // Safe via 'in'
*/