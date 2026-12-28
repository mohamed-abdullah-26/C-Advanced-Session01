using C__Advanced_Session01.Complete_Exercise;
using Microsoft.VisualBasic;
using System.Data;
using System.Reflection.Metadata;
using System.Runtime.InteropServices.Marshalling;
using System.Runtime.Intrinsics.X86;

namespace C__Advanced_Session01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            //A generic class is a class defined with one or more type parameters that are specified when the class is instantiated, allowing it to work with different data types while preserving type safety
            // Why use generics
            // 1. Type Safety: Generics provide compile-time type checking, reducing the risk of runtime errors.
            // 2. Code Reusability: Generics allow you to create reusable code that can work with different data types without duplicating code.
            // 3. Performance: Generics can improve performance by avoiding boxing and unboxing operations for value types.
            #endregion
            #region Q2
            Container<int> Cont = new Container<int>();
            Cont.Add(42);
            Console.WriteLine(Cont.Get());

            #endregion
            #region Q3
            // multiple generic type parameters can be defined in a class by specifying them within angle brackets (<>) after the class name. Each type parameter can be used independently within the class, allowing for greater flexibility and reusability of the class with different combinations of data types.
            Pair<int, string> student = new Pair<int, string>(1, "Mohamed");
            Console.WriteLine($"Student ID: {student.Key}, Name: {student.Value}");
            Pair<string, double> product = new Pair<string, double>("Laptop", 999.99);
            Console.WriteLine($"Product Name: {product.Key}, Price: {product.Value}");

            #endregion
            #region Q4
            //What is a generic method
            //A generic method is a method that is defined with one or more type parameters, allowing it to work with different data types while preserving type safety. The type parameters are specified when the method is called, enabling the method to operate on various data types without duplicating code.
            int a = 5;
            int b = 10;
            Console.WriteLine($"Before swap: a = {a}, b = {b}");
            Swap.SwapValues<int>(ref a, ref b);
            Console.WriteLine($"After swap: a = {a}, b = {b}");
            #endregion
            #region Q5
            int[] numbers = { 1, 5, 3, 9, 2 };
            int max = FindMax.FindMaximum(numbers);
            Console.WriteLine($"Maximum value in the array: {max}");
            #endregion
            #region Q6
            //A generic interface defines a contract with one or more type parameters (such as T), allowing implementing classes to specify the concrete types while keeping type safety and reusability

            #endregion
            #region Q7
            // What is the 'struct' constraint ?
            //The 'struct' constraint in C# is used in generic type definitions to specify that the type parameter must be a value type (struct). This constraint ensures that only value types can be used as arguments for the generic type, preventing reference types from being used. It allows for better performance and memory management when working with value types in generic classes or methods.

            #endregion
            #region Q8
            //What is the 'class' constraint?
            //The 'class' constraint in C# is used in generic type definitions to specify that the type parameter must be a reference type (class). This constraint ensures that only reference types can be used as arguments for the generic type, preventing value types from being used. It allows for better memory management and enables the use of features specific to reference types, such as inheritance and polymorphism, when working with generic classes or methods.    
            #endregion
            #region Q9
            // What is the 'new()' constraint?
            //The 'new()' constraint in C# is used in generic type definitions to specify that the type parameter must have a public parameterless constructor. This constraint ensures that instances of the generic type can be created using the 'new' keyword without requiring any arguments. It allows for the creation of objects of the specified type within the generic class or method, enabling flexibility and reusability while maintaining type safety.
            #endregion
            #region Q10
            //  What is the interface constraint?
            //The interface constraint in C# is used in generic type definitions to specify that the type parameter must implement a specific interface. This constraint ensures that only types that adhere to the specified interface can be used as arguments for the generic type. It allows for polymorphism and enables the use of methods and properties defined in the interface when working with generic classes or methods, promoting code reusability and flexibility.

            #endregion
            #region Q11
            //What is the base class constraint? 
            //The base class constraint in C# is used in generic type definitions to specify that the type parameter must inherit from a specific base class. This constraint ensures that only types that derive from the specified base class can be used as arguments for the generic type. It allows for polymorphism and enables the use of methods and properties defined in the base class when working with generic classes or methods, promoting code reusability and flexibility.

            #endregion
            #region Q12
            // How do you apply multiple constraints ?
            //In C#, you can apply multiple constraints to a generic type parameter by separating them with commas within the where clause. This allows you to specify that the type parameter must satisfy multiple conditions, such as implementing specific interfaces, inheriting from a base class, or having a parameterless constructor. By combining constraints, you can enforce stricter requirements on the types that can be used with your generic class or method, ensuring that they meet all necessary criteria for proper functionality.

            #endregion
            #region Q13 
            // What does the 'default' keyword do in generics?
            //In C#, the 'default' keyword is used in generics to obtain the default value of a type parameter. When used with a generic type parameter, 'default(T)' returns the default value for that specific type. For reference types, it returns null, while for value types, it returns the zero-initialized value (e.g., 0 for numeric types, false for bool, etc.). This allows you to work with generic types without knowing their specific types at compile time and provides a way to initialize variables of generic types with their default values.
            #endregion
            #region Q15
            //  Covariance enables you to use a more derived type than originally specified on generic interfaces and delegates, preserving assignment compatibility in output positions. The out keyword marks a type parameter as covariant, guaranteeing it is only returned (output), never accepted as a method argument


            IProducer<string> stringProducer = new StringProducer();
            IProducer<object> objectProducer = stringProducer;

            Console.WriteLine(objectProducer.Produce());
            #endregion
            #region Q16
            // What is contravariance?
            //Contravariance allows you to use a more generic (less derived) type than originally specified on generic interfaces and delegates, preserving assignment compatibility in input positions. The in keyword marks a type parameter as contravariant, guaranteeing it is only accepted as a method argument, never returned (output).
            IConsumer<object> objectConsumer = new ObjectConsumer();
            IConsumer<string> stringConsumer = objectConsumer; 

            stringConsumer.Consume("Hello");
            #endregion
            #region Q17
            //What is the difference between covariance and contravariance ?
            //Covariance allows you to use a more derived type than originally specified, while contravariance allows you to use a more generic (less derived) type than originally specified. Covariance is applied to output positions (return types), while contravariance is applied to input positions (method arguments). Covariance uses the out keyword, while contravariance uses the in keyword.



            #endregion
            #region Q18
            //How do static members work in generic types?
            // A generic Cache<TKey, TValue> stores key-value entries with an optional expiration time so expired entries are evicted on read.

            #endregion
            #region Q19 
            // How can you inherit from a generic class? 
            // In C#, you can inherit from a generic class by specifying the type parameters of the base class when defining the derived class. The derived class can either provide specific types for the base class's type parameters or remain generic itself by introducing its own type parameters. This allows the derived class to inherit the functionality of the generic base class while potentially adding its own behavior or constraints.

            #endregion
            #region Q20
            var cache = new Cache<string, string>();
            cache.Add("otp", "1234", TimeSpan.FromSeconds(5));

            Console.WriteLine(cache.Contains("otp")); 
            Console.WriteLine(cache.Get("otp"));     
            cache.Remove("otp");
            #endregion





        }
    }
}
