/*
 * BeOrSy - Bewerbungsorganisationssystem
 * 
 * Copyright:   Oliver Kind - 2026
 * License:     LGPL
 * 
 * Desctiption:
 * Class that contains Data of a Company Trade and provide Methodes to handle them
 * 
 * 
 * This program is free software; you can redistribute it and/or modify
 * it under the terms of the LGPL General Public License as published by
 * the Free Software Foundation; either version 3 of the License, or
 * (at your option) any later version.
 * 
 * This program is distributed WITHOUT ANY WARRANTY; without even the implied
 * warranty of MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the
 * LGPL General Public License for more details.
 * 
 * You should have received a copy of the GNU General Public License
 * along with this program; if not check the GitHub-Repository.
 * 
 * */

using OLKI.Toolbox.Common;
using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing.Design;
using System.Xml.Linq;

namespace OLKI.Programme.BeOrSy.src.Project
{
    /// <summary>
    /// Class that contains Data of a Company Trade and provide Methodes to handle them
    /// </summary>
    public class TradeItem : ItemBase
    {
        #region Properties
        /// <summary>
        /// The new Name of the Item
        /// </summary>
        private string _titleNew;
        /// <summary>
        /// Get or set the new Name of the Item
        /// </summary>
        [Category("Allgemein")]
        [DefaultValue("")]
        [Description("Neue Benennung der Branche.")]
        [DisplayName("Benennung neu")]
        public string TitleNew
        {
            get => string.IsNullOrEmpty(this._titleNew) || this._titleNew == this._title ? "" : this._titleNew;
            set
            {
                this._titleNew = value;
                base.Changed = true;
            }
        }
        #endregion

        #region Methods
        /// <summary>
        /// Initializes a new instance of the TradeItem class.
        /// </summary>
        /// <param name="Title">Title of the trade item</param>
        public TradeItem(string Title)
        {
            this._title = Title;
        }
        #endregion
    }
}