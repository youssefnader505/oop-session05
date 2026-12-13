// Theoretical Questions
//
// Q1: Object Copying
// a) Assigning one reference-type variable to another copies the reference, so both variables refer to the same object.
// b) No. Assignment alone does not create a new object; it copies the reference.
// c) Copying an object creates a separate object, while copying its reference makes another variable point to the existing object.
//
// Q2: Shallow Copy vs Deep Copy
// a) A shallow copy creates a new object and copies its fields as they are.
// b) A deep copy creates a new object and also creates independent copies of its referenced objects.
// c) In a shallow copy, reference-type fields are copied as references, so the original and copy share the referenced objects.
// d) In a deep copy, referenced objects are copied too, so changes to them do not affect the original.
// e) Deep copying is safer when the copied object and original must be modified independently, such as when editing a saved draft.
//
// Q3: Static Members
// a) A static field belongs to the class and is shared by all instances; an instance field belongs to one object.
// b) A static method belongs to the class and can be called without an instance. It cannot directly access instance members because it has no specific object; it can access them through an object reference.
// c) A static constructor initializes static data. The runtime executes it automatically once, before the type is first used; it is not called manually.
// d) A static class contains only static members and cannot be instantiated.
//
// Q4: Extension Methods
// a) An extension method adds callable method syntax to an existing type without modifying that type or creating a derived type.
// b) The first parameter must use the 'this' keyword to identify the type being extended.
// c) An extension method must be declared in a non-nested, non-generic static class, and the method itself must be static.
// d) No. An extension method cannot access private members; it has the same access to members as other external code.
//
// Q5: Partial Classes and Partial Methods
// a) A partial class is one class whose declaration is split across multiple files; the compiler combines the parts into one type.
// b) Splitting a class can organize related functionality into separate files and make large classes easier to maintain.
// c) A partial method is a method declared in one part of a partial type and optionally implemented in another part.
// d) For a private void partial method with no implementation, the compiler removes its declaration and calls. Partial methods with explicit accessibility or a non-void return type generally require an implementation.
