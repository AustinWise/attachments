Shows that a missing transitive dependency causes a run time error.
Ideally it would be caught at build time when building my-library.

Note that the problem can be detected when building my-binary if the type is accessed directly.
For example:

```c#
Console.WriteLine(my_library.JsonStuff.GetIntsAsync());
```

Results in a CS0012 error:

> error CS0012: The type 'IAsyncEnumerable<>' is defined in an assembly that is not referenced.
