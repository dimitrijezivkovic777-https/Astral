using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Astral
{
    public partial class Form1 : Form
    {
        private List<ZodiacSign> _signs;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            InitializeZodiacSigns();
            var names = _signs.Select(s => s.Name).ToArray();
            cmbSign.Items.AddRange(names);
            cmbSign.SelectedIndex = 0;
            cmbSignB.Items.AddRange(names);
            cmbSignB.SelectedIndex = 0;
            dtpBirth.Value = DateTime.Today;
            dtpBirthB.Value = DateTime.Today;
            txtNameA.Text = "";
            txtNameB.Text = "";
        }

        private void btnShow_Click(object? sender, EventArgs e)
        {
            var sign = ResolveSign(cmbSign, dtpBirth);
            DisplaySignInto(sign, txtNameA.Text.Trim(), rtbInfoA, picSymbolA);
        }

        private void btnShowB_Click(object? sender, EventArgs e)
        {
            var sign = ResolveSign(cmbSignB, dtpBirthB);
            DisplaySignInto(sign, txtNameB.Text.Trim(), rtbInfoB, picSymbolB);
        }

        private void btnCompare_Click(object? sender, EventArgs e)
        {
            var signA = ResolveSign(cmbSign, dtpBirth);
            var signB = ResolveSign(cmbSignB, dtpBirthB);
            if (signA == null || signB == null)
            {
                rtbCompare.Text = "Unable to determine both signs.";
                return;
            }

            var (score, reason) = CompareSigns(signA, signB);
            rtbCompare.Clear();
            rtbCompare.AppendText($"Compatibility Score: {score}/100\n\n");
            rtbCompare.AppendText(reason);
        }

        private ZodiacSign ResolveSign(ComboBox combo, DateTimePicker dtp)
        {
            if (combo.SelectedItem is string sel && !string.IsNullOrEmpty(sel))
            {
                var byName = GetSignByName(sel);
                if (byName != null) return byName;
            }
            return GetSignByDate(dtp.Value);
        }

        private void InitializeZodiacSigns()
        {
            _signs = new List<ZodiacSign>
            {
                new ZodiacSign("Aries", new DateTimeRange(3,21,4,19), "Fire", "Mars", "♈", "Mar 21 - Apr 19",
                    "Aries are courageous, energetic, and a natural leader.",
                    new[]{"Courageous","Confident","Enthusiastic"},
                    new[]{"Impatient","Short-tempered"},
                    new[]{"Leo","Sagittarius"}, new[]{1,9}, new[]{"Red"}),
                new ZodiacSign("Taurus", new DateTimeRange(4,20,5,20), "Earth", "Venus", "♉", "Apr 20 - May 20",
                    "Taurus are reliable, patient, and enjoy the finer things.",
                    new[]{"Reliable","Patient","Practical"},
                    new[]{"Stubborn","Possessive"},
                    new[]{"Virgo","Capricorn"}, new[]{2,6,9}, new[]{"Green","Pink"}),
                new ZodiacSign("Gemini", new DateTimeRange(5,21,6,20), "Air", "Mercury", "♊", "May 21 - Jun 20",
                    "Gemini are adaptable, outgoing, and intellectual.",
                    new[]{"Adaptable","Outgoing","Intelligent"},
                    new[]{"Indecisive","Impulsive"},
                    new[]{"Libra","Aquarius"}, new[]{3,7}, new[]{"Yellow","Light Green"}),
                new ZodiacSign("Cancer", new DateTimeRange(6,21,7,22), "Water", "Moon", "♋", "Jun 21 - Jul 22",
                    "Cancer are emotional, intuitive, and caring.",
                    new[]{"Caring","Protective","Intuitive"},
                    new[]{"Moody","Overly Sensitive"},
                    new[]{"Scorpio","Pisces"}, new[]{2,7}, new[]{"Silver","White"}),
                new ZodiacSign("Leo", new DateTimeRange(7,23,8,22), "Fire", "Sun", "♌", "Jul 23 - Aug 22",
                    "Leo are confident, generous, and charismatic.",
                    new[]{"Generous","Warm-hearted","Creative"},
                    new[]{"Arrogant","Stubborn"},
                    new[]{"Aries","Sagittarius"}, new[]{1,3}, new[]{"Gold","Orange"}),
                new ZodiacSign("Virgo", new DateTimeRange(8,23,9,22), "Earth", "Mercury", "♍", "Aug 23 - Sep 22",
                    "Virgo are analytical, practical, and hardworking.",
                    new[]{"Analytical","Reliable","Modest"},
                    new[]{"Overcritical","Worrying"},
                    new[]{"Taurus","Capricorn"}, new[]{5,7}, new[]{"Brown","Navy"}),
                new ZodiacSign("Libra", new DateTimeRange(9,23,10,22), "Air", "Venus", "♎", "Sep 23 - Oct 22",
                    "Libra are diplomatic, gracious, and fair-minded.",
                    new[]{"Diplomatic","Social","Peaceful"},
                    new[]{"Indecisive","Avoids Confrontation"},
                    new[]{"Gemini","Aquarius"}, new[]{6,9}, new[]{"Pink","Blue"}),
                new ZodiacSign("Scorpio", new DateTimeRange(10,23,11,21), "Water", "Pluto", "♏", "Oct 23 - Nov 21",
                    "Scorpio are passionate, resourceful, and determined.",
                    new[]{"Passionate","Determined","Brave"},
                    new[]{"Jealous","Secretive"},
                    new[]{"Cancer","Pisces"}, new[]{8,11}, new[]{"Black","Maroon"}),
                new ZodiacSign("Sagittarius", new DateTimeRange(11,22,12,21), "Fire", "Jupiter", "♐", "Nov 22 - Dec 21",
                    "Sagittarius are adventurous, optimistic, and freedom-loving.",
                    new[]{"Optimistic","Independent","Honest"},
                    new[]{"Tactless","Restless"},
                    new[]{"Aries","Leo"}, new[]{3,7}, new[]{"Purple","Blue"}),
                new ZodiacSign("Capricorn", new DateTimeRange(12,22,1,19), "Earth", "Saturn", "♑", "Dec 22 - Jan 19",
                    "Capricorn are disciplined, responsible, and practical.",
                    new[]{"Disciplined","Responsible","Ambitious"},
                    new[]{"Pessimistic","Stubborn"},
                    new[]{"Taurus","Virgo"}, new[]{4,8}, new[]{"Brown","Gray"}),
                new ZodiacSign("Aquarius", new DateTimeRange(1,20,2,18), "Air", "Uranus", "♒", "Jan 20 - Feb 18",
                    "Aquarius are independent, progressive, and humanitarian.",
                    new[]{"Independent","Inventive","Humanitarian"},
                    new[]{"Unpredictable","Detached"},
                    new[]{"Gemini","Libra"}, new[]{4,7}, new[]{"Blue","Turquoise"}),
                new ZodiacSign("Pisces", new DateTimeRange(2,19,3,20), "Water", "Neptune", "♓", "Feb 19 - Mar 20",
                    "Pisces are compassionate, artistic, and intuitive.",
                    new[]{"Compassionate","Artistic","Intuitive"},
                    new[]{"Escapist","Overly Trusting"},
                    new[]{"Cancer","Scorpio"}, new[]{3,9}, new[]{"Sea Green","Lavender"})
            };
        }

        private ZodiacSign GetSignByDate(DateTime date)
        {
            int m = date.Month;
            int d = date.Day;
            // Handle cross-year ranges (Capricorn)
            foreach (var s in _signs)
            {
                if (s.Range.Contains(m, d))
                    return s;
            }
            // fallback
            return _signs.First();
        }

        private ZodiacSign? GetSignByName(string name)
        {
            return _signs.FirstOrDefault(s => string.Equals(s.Name, name, StringComparison.OrdinalIgnoreCase));
        }

        private void DisplaySignInto(ZodiacSign sign, string personName, RichTextBox output, PictureBox picture)
        {
            output.Clear();
            output.AppendText($"{(string.IsNullOrEmpty(personName) ? "Person" : personName)} - Natal Card\n");
            output.AppendText($"Sun: {sign.Name} {sign.Glyph}\n");
            output.AppendText($"Date Range: {sign.DisplayRange}\n");
            output.AppendText($"Element: {sign.Element}\n");
            output.AppendText($"Ruling Planet: {sign.RulingPlanet}\n\n");
            output.AppendText($"About: {sign.Description}\n\n");
            output.AppendText("Strengths: " + string.Join(", ", sign.Strengths) + "\n");
            output.AppendText("Weaknesses: " + string.Join(", ", sign.Weaknesses) + "\n\n");
            output.AppendText("Best Matches: " + string.Join(", ", sign.BestMatches) + "\n");
            output.AppendText("Lucky Numbers: " + string.Join(", ", sign.LuckyNumbers) + "\n");
            output.AppendText("Colors: " + string.Join(", ", sign.Colors) + "\n");

            // Simple natal extras (professional app would compute moon/rising with time/location)
            output.AppendText("\nAdditional Notes:\n");
            output.AppendText("- For a full natal chart (moon, rising, houses) the exact birth time & location are required.\n");
            output.AppendText("- This demo shows the Sun (core) profile and basic compatibility heuristics.\n");

            // Draw glyph into picture box
            var bmp = new Bitmap(picture.Width, picture.Height);
            using (var g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.White);
                using var f = new Font("Segoe UI Symbol", 48, FontStyle.Regular, GraphicsUnit.Point);
                var sz = g.MeasureString(sign.Glyph, f);
                g.DrawString(sign.Glyph, f, Brushes.Black, (bmp.Width - sz.Width) / 2, (bmp.Height - sz.Height) / 2);
            }
            picture.Image?.Dispose();
            picture.Image = bmp;
        }

        private (int score, string reason) CompareSigns(ZodiacSign a, ZodiacSign b)
        {
            int score = 50; // neutral base
            var reasons = new List<string>();

            // Element relationship
            if (a.Element == b.Element)
            {
                score += 20;
                reasons.Add($"Both are {a.Element} signs — strong natural understanding.");
            }
            else if ((a.Element == "Fire" && b.Element == "Air") || (a.Element == "Air" && b.Element == "Fire")
                || (a.Element == "Earth" && b.Element == "Water") || (a.Element == "Water" && b.Element == "Earth"))
            {
                score += 15;
                reasons.Add($"{a.Element} pairs well with {b.Element} — complementary energies.");
            }
            else if ((a.Element == "Fire" && b.Element == "Water") || (a.Element == "Water" && b.Element == "Fire")
                || (a.Element == "Earth" && b.Element == "Air") || (a.Element == "Air" && b.Element == "Earth"))
            {
                score -= 10;
                reasons.Add($"{a.Element} and {b.Element} can have opposing priorities — needs work.");
            }

            // Ruling planet affinity (simple heuristic)
            if (string.Equals(a.RulingPlanet, b.RulingPlanet, StringComparison.OrdinalIgnoreCase))
            {
                score += 10;
                reasons.Add("Share the same ruling planet — similar drives and priorities.");
            }

            // Lucky numbers overlap
            var commonNumbers = a.LuckyNumbers.Intersect(b.LuckyNumbers).ToArray();
            if (commonNumbers.Length > 0)
            {
                score += 5 * commonNumbers.Length;
                reasons.Add($"Shared lucky numbers: {string.Join(", ", commonNumbers)} — small bond indicator.");
            }

            // Best matches heuristic
            if (a.BestMatches.Contains(b.Name) || b.BestMatches.Contains(a.Name))
            {
                score += 10;
                reasons.Add("One or both signs list the other as a good match (traditional match).\n");
            }

            // Clamp score 0..100
            score = Math.Max(0, Math.Min(100, score));

            if (!reasons.Any()) reasons.Add("No strong elemental or planetary alignment detected; compatibility depends on individuals and full natal charts.");

            var explanation = string.Join("\n", reasons);
            explanation += "\n\nCompatibility is an overview — a professional synastry chart (using full natal charts) provides much deeper insight.";
            return (score, explanation);
        }
    }

    internal class ZodiacSign
    {
        public string Name { get; }
        public DateTimeRange Range { get; }
        public string Element { get; }
        public string RulingPlanet { get; }
        public string Glyph { get; }
        public string DisplayRange { get; }
        public string Description { get; }
        public string[] Strengths { get; }
        public string[] Weaknesses { get; }
        public string[] BestMatches { get; }
        public int[] LuckyNumbers { get; }
        public string[] Colors { get; }

        public ZodiacSign(string name, DateTimeRange range, string element, string rulingPlanet, string glyph, string displayRange,
            string description, string[] strengths, string[] weaknesses, string[] bestMatches, int[] luckyNumbers, string[] colors)
        {
            Name = name;
            Range = range;
            Element = element;
            RulingPlanet = rulingPlanet;
            Glyph = glyph;
            DisplayRange = displayRange;
            Description = description;
            Strengths = strengths;
            Weaknesses = weaknesses;
            BestMatches = bestMatches;
            LuckyNumbers = luckyNumbers;
            Colors = colors;
        }
    }

    internal class DateTimeRange
    {
        public int StartMonth { get; }
        public int StartDay { get; }
        public int EndMonth { get; }
        public int EndDay { get; }

        public DateTimeRange(int startMonth, int startDay, int endMonth, int endDay)
        {
            StartMonth = startMonth;
            StartDay = startDay;
            EndMonth = endMonth;
            EndDay = endDay;
        }

        public bool Contains(int month, int day)
        {
            // If range doesn't cross year boundary
            if (StartMonth < EndMonth || (StartMonth == EndMonth && StartDay <= EndDay))
            {
                var start = new DateTime(2000, StartMonth, StartDay);
                var end = new DateTime(2000, EndMonth, EndDay);
                var current = new DateTime(2000, month, day);
                return current >= start && current <= end;
            }
            else
            {
                // Crosses year boundary (e.g., Dec 22 - Jan 19)
                var start = new DateTime(2000, StartMonth, StartDay);
                var end = new DateTime(2001, EndMonth, EndDay);
                var current = new DateTime(2000, month, day);
                var currentAlt = new DateTime(2001, month, day);
                return (current >= start && current <= new DateTime(2000, 12, 31)) || (currentAlt >= new DateTime(2001,1,1) && currentAlt <= end);
            }
        }
    }
}
