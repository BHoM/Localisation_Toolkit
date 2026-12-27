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
        [Description("Convert SI units (candelas) into millicandelas.")]
        [Input("candelas", "The number of candelas to convert.", typeof(LuminousIntensity))]
        [Output("millicandelas", "The number of millicandelas.")]
        public static double ToMillicandela(this double candelas)
        {
            return candelas * 1000;
        }

        /***************************************************/

        [Description("Convert millicandelas into SI units (candelas).")]
        [Input("millicandelas", "The number of millicandelas to convert.")]
        [Output("candelas", "The number of candelas.", typeof(LuminousIntensity))]
        public static double FromMillicandela(this double millicandelas)
        {
            return millicandelas / 1000;
        }
    }
}
