/*
 *  AquaMate, home aquariums manager.
 *  Copyright (C) 2019-2026 by Sergey V. Zhdanovskih.
 *
 *  Licensed under the GNU General Public License (GPL) v3.
 *  See LICENSE file in the project root for full license information.
 */

using System;
using System.Collections.Generic;
using AquaMate.UI;

namespace AquaMate.Core
{
    /// <summary>
    ///   Minimal view factory: the UI host registers concrete implementations
    ///   of Core view interfaces, Core resolves them without a UI reference.
    /// </summary>
    public static class ViewFactory
    {
        private static readonly Dictionary<Type, Func<object[], object>> fRegistrations = new Dictionary<Type, Func<object[], object>>();

        public static void Reset()
        {
            fRegistrations.Clear();
        }

        public static void Register<TView>(Func<object[], TView> factory) where TView : class
        {
            fRegistrations[typeof(TView)] = (args) => factory(args);
        }

        public static TView Resolve<TView>(params object[] parameters) where TView : class, IView
        {
            Func<object[], object> factory;
            if (!fRegistrations.TryGetValue(typeof(TView), out factory)) {
                throw new ALException("View type is not registered: " + typeof(TView).FullName);
            }

            return (TView)factory(parameters);
        }
    }
}
