/*
 * This file is part of the Buildings and Habitats object Model (BHoM)
 * Copyright (c) 2015 - 2027, the respective contributors. All rights reserved.
 *
 * Each contributor holds copyright over their respective contributions.
 * The project versioning (Git) records all such contribution source information.
 *
 *
 * The BHoM is free software: you can redistribute it and/or modify
 * it under the terms of the GNU Lesser General Public License as published by
 * the Free Software Foundation, either version 3.0 of the License, or
 * (at your option) any later version.
 *
 * The BHoM is distributed in the hope that it will be useful,
 * but WITHOUT ANY WARRANTY; without even the implied warranty of
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the
 * GNU Lesser General Public License for more details.
 *
 * You should have received a copy of the GNU Lesser General Public License
 * along with this code. If not, see <https://www.gnu.org/licenses/lgpl-3.0.html>.
 */

using System.ComponentModel;
using BH.oM.Base.Attributes;
using BH.oM.Quantities.Attributes;

namespace BH.Engine.Units
{
    public static partial class Convert
    {
        [Description("Express SI luminous intensity in candelas without changing its value.")]
        [Input("luminousIntensity", "The SI luminous intensity.", typeof(LuminousIntensity))]
        [Output("candelas", "The number of candelas.")]
        public static double ToCandela(this double luminousIntensity)
        {
            return luminousIntensity;
        }

        /***************************************************/

        [Description("Return candelas as SI luminous intensity without changing the value.")]
        [Input("candelas", "The number of candelas to convert.")]
        [Output("luminousIntensity", "The SI luminous intensity.", typeof(LuminousIntensity))]
        public static double FromCandela(this double candelas)
        {
            return candelas;
        }
    }
}
