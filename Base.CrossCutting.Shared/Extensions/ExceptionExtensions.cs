namespace Base.CrossCutting.Shared.Extensions
{
    public static class ExceptionExtensions
    {
        public static Exception GetRootException(this Exception ex)
        {
            var current = ex;
            while (current.InnerException != null)
                current = current.InnerException;

            return current;
        }
    }

}
