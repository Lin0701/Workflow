//namespace Microsoft.EntityFrameworkCore
//{
//    public static class SqlFunctions
//    {
//        public static string Right(this string? s, int length)
//            => throw new InvalidOperationException();
//        public static string Left(this string? s, int length)
//            => throw new InvalidOperationException();

//        public static void Register(ModelBuilder modelBuilder)
//        {
//            var right_fb = modelBuilder.HasDbFunction(() => Right(default, default))
//                .HasName("RIGHT").IsBuiltIn(true).IsNullable(true);
//            right_fb.HasParameter("s").PropagatesNullability(true);

//            var left_fb = modelBuilder.HasDbFunction(() => Left(default, default))
//                .HasName("LEFT").IsBuiltIn(true).IsNullable(true);
//            left_fb.HasParameter("s").PropagatesNullability(true);
//        }
//    }
//}
