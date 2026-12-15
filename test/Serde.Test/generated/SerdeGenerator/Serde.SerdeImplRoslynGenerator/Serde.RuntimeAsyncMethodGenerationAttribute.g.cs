namespace System.Runtime.CompilerServices
{
    [global::System.AttributeUsage(global::System.AttributeTargets.Method)]
    internal sealed class RuntimeAsyncMethodGenerationAttribute : global::System.Attribute
    {
        public RuntimeAsyncMethodGenerationAttribute(bool runtimeAsync)
        {
            RuntimeAsync = runtimeAsync;
        }

        public bool RuntimeAsync { get; }
    }
}
