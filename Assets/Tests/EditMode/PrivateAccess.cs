using System;
using System.Reflection;

namespace SnoozeTest.Tests
{
    /// <summary>
    /// The one place tests reach private fields and methods of game code, so game code never has to
    /// open anything up just for a test.
    /// </summary>
    internal static class PrivateAccess
    {
        private const BindingFlags AnyInstanceMember = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

        public static void SetField(object target, string fieldName, object value) =>
            FindField(target.GetType(), fieldName).SetValue(target, value);

        public static T GetField<T>(object target, string fieldName) =>
            (T)FindField(target.GetType(), fieldName).GetValue(target);

        public static object CallMethod(object target, string methodName) =>
            FindMethod(target.GetType(), methodName).Invoke(target, null);

        private static FieldInfo FindField(Type type, string fieldName) =>
            type.GetField(fieldName, AnyInstanceMember)
            ?? throw new MissingFieldException(type.Name, fieldName);

        private static MethodInfo FindMethod(Type type, string methodName) =>
            type.GetMethod(methodName, AnyInstanceMember, null, Type.EmptyTypes, null)
            ?? throw new MissingMethodException(type.Name, methodName);
    }
}
