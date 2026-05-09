using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace WOWItemMaker.Helpers
{
    /// <summary>
    /// Helper class for loading ComboBox items from text files
    /// </summary>
    public static class ComboBoxLoader
    {
        private static readonly Regex LineSplitRegex = new Regex("\r\n");

        /// <summary>
        /// Loads items from a text file into a single ComboBox
        /// </summary>
        /// <param name="comboBox">The ComboBox to populate</param>
        /// <param name="filePath">Path to the text file (relative to Data folder)</param>
        public static void LoadComboBoxFromTxt(ComboBox comboBox, string filePath)
        {
            LoadComboBoxFromTxt(comboBox, new[] { filePath });
        }

        /// <summary>
        /// Loads items from a text file into multiple ComboBoxes
        /// </summary>
        /// <param name="comboBoxes">Array of ComboBoxes to populate</param>
        /// <param name="filePath">Path to the text file (relative to Data folder)</param>
        public static void LoadComboBoxFromTxt(ComboBox[] comboBoxes, string filePath)
        {
            if (comboBoxes == null || comboBoxes.Length == 0)
                return;

            try
            {
                string fullPath = Path.Combine("Data", filePath);
                
                if (!File.Exists(fullPath))
                {
                    MessageBox.Show($"文件不存在：{fullPath}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string content = File.ReadAllText(fullPath);
                string[] lines = LineSplitRegex.Split(content);

                foreach (var comboBox in comboBoxes)
                {
                    comboBox.Items.Clear();
                    foreach (string line in lines)
                    {
                        if (!string.IsNullOrEmpty(line))
                            comboBox.Items.Add(line);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"加载文件 {filePath} 失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Loads items from different text files based on class index
        /// </summary>
        /// <param name="comboBox">The ComboBox to populate</param>
        /// <param name="baseFilePath">Base file path pattern (e.g., "subclass")</param>
        /// <param name="classIndex">The class index to determine which file to load</param>
        public static void LoadSubClassComboBox(ComboBox comboBox, string baseFilePath, int classIndex)
        {
            try
            {
                string filePath = Path.Combine("Data", $"{baseFilePath}{classIndex}.txt");
                
                if (!File.Exists(filePath))
                {
                    MessageBox.Show($"子类文件不存在：{filePath}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string content = File.ReadAllText(filePath);
                string[] lines = LineSplitRegex.Split(content);

                comboBox.Items.Clear();
                foreach (string line in lines)
                {
                    if (!string.IsNullOrEmpty(line))
                        comboBox.Items.Add(line);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"加载子类文件失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
