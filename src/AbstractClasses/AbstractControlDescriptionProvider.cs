using System;
using System.ComponentModel;

namespace Nove.AbstractClasses
{
    /// <summary>
    /// Design-time helper only. The Windows Forms Designer must create an instance of a form's base class to draw it,
    /// and it cannot instantiate an abstract class. This provider tells the Designer to use the concrete
    /// <typeparamref name="TBase"/> (UserControl or Form) in place of the abstract <typeparamref name="TAbstract"/>.
    /// It has no effect at run time: the classes stay abstract for the application.
    /// </summary>
    public class AbstractControlDescriptionProvider<TAbstract, TBase> : TypeDescriptionProvider
    {
        public AbstractControlDescriptionProvider() : base(TypeDescriptor.GetProvider(typeof(TAbstract))) { }

        public override Type GetReflectionType(Type objectType, object instance)
        {
            if (objectType == typeof(TAbstract)) return typeof(TBase);
            return base.GetReflectionType(objectType, instance);
        }

        public override object CreateInstance(IServiceProvider provider, Type objectType, Type[] argTypes, object[] args)
        {
            if (objectType == typeof(TAbstract)) objectType = typeof(TBase);
            return base.CreateInstance(provider, objectType, argTypes, args);
        }
    }
}
