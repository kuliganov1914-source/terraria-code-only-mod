using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;

namespace GodslayersLegacy.Systems
{
    internal static class PixelArtRuntime
    {
        public const int AurelionFrameSize = 192;
        public const int AurelionStates = 5;
        public const int AurelionFramesPerState = 4;

        private static readonly Color Outline = new Color(12, 16, 35);
        private static readonly Color Navy = new Color(20, 35, 70);
        private static readonly Color Blue = new Color(35, 75, 125);
        private static readonly Color Cyan = new Color(100, 220, 225);
        private static readonly Color Ice = new Color(180, 245, 235);
        private static readonly Color GoldDark = new Color(145, 75, 25);
        private static readonly Color Gold = new Color(245, 165, 45);
        private static readonly Color Yellow = new Color(255, 225, 135);
        private static readonly Color White = new Color(255, 250, 215);
        private static readonly Color Violet = new Color(110, 65, 140);
        private static readonly Color RedDark = new Color(100, 30, 50);
        private static readonly Color Orange = new Color(238, 90, 30);

        private static Texture2D aurelion;
        private static Texture2D solarSpear;
        private static Texture2D pyroBolt;
        private static Texture2D explosion;
        private static Texture2D particle;

        public static Texture2D Aurelion => Get(ref aurelion, CreateAurelion);
        public static Texture2D SolarSpear => Get(ref solarSpear, CreateSolarSpear);
        public static Texture2D PyroBolt => Get(ref pyroBolt, CreatePyroBolt);
        public static Texture2D Explosion => Get(ref explosion, CreateExplosion);
        public static Texture2D Particle => Get(ref particle, CreateParticle);

        public static void Unload() {
            if (Main.dedServ) {
                return;
            }

            Main.QueueMainThreadAction(() => {
                DisposeTexture(aurelion);
                DisposeTexture(solarSpear);
                DisposeTexture(pyroBolt);
                DisposeTexture(explosion);
                DisposeTexture(particle);
                aurelion = null;
                solarSpear = null;
                pyroBolt = null;
                explosion = null;
                particle = null;
            });
        }

        private static void DisposeTexture(Texture2D texture) {
            texture?.Dispose();
        }

        private static Texture2D Get(ref Texture2D texture, Func<Texture2D> factory) {
            if (Main.dedServ) {
                return null;
            }

            if (texture == null) {
                texture = factory();
            }

            return texture;
        }

        private static Texture2D CreateTexture(int width, int height, Color[] pixels) {
            if (Main.graphics == null || Main.graphics.GraphicsDevice == null) {
                return null;
            }

            Texture2D texture = new Texture2D(Main.graphics.GraphicsDevice, width, height);
            texture.SetData(pixels);
            return texture;
        }

        private static Texture2D MakeSheet(PixelCanvas[] frames) {
            int width = frames[0].Width;
            int height = frames[0].Height;
            Color[] pixels = new Color[width * height * frames.Length];
            for (int i = 0; i < frames.Length; i++) {
                Array.Copy(frames[i].Pixels, 0, pixels, i * frames[i].Pixels.Length, frames[i].Pixels.Length);
            }

            return CreateTexture(width, height * frames.Length, pixels);
        }

        private static Texture2D CreateAurelion() {
            PixelCanvas[] frames = new PixelCanvas[AurelionStates * AurelionFramesPerState];
            for (int state = 0; state < AurelionStates; state++) {
                for (int animation = 0; animation < AurelionFramesPerState; animation++) {
                    frames[state * AurelionFramesPerState + animation] = DrawAurelion(state, animation).Upscale(3);
                }
            }

            return MakeSheet(frames);
        }

        private static PixelCanvas DrawAurelion(int state, int animation) {
            PixelCanvas canvas = new PixelCanvas(64, 64);
            Random random = new Random(7300 + state * 997 + animation * 97);
            int flap = new[] { 0, 1, 0, -1 }[animation];
            float spread = state == 1 ? 0.62f : state >= 2 ? 1.12f : 1f;
            float widthScale = state == 1 ? 0.75f : 1f;

            for (int sideIndex = 0; sideIndex < 2; sideIndex++) {
                int side = sideIndex == 0 ? -1 : 1;
                float centerX = 32 + side * 12 * spread;
                canvas.Ellipse(centerX, 28, 13 * spread, 10, Outline, random, 0.14f);
                canvas.Ellipse(centerX, 28, 10 * spread, 7, Navy, random, 0.12f);
                canvas.Feather(new Vector2(32 + side * 3, 24), new Vector2(32 + side * 25 * spread, 3 + flap * 2 + (state == 1 ? 12 : 0)), 13 * widthScale,
                    Outline, GoldDark, Gold, Yellow, random, -side * 4f);
                canvas.Feather(new Vector2(32 + side * 4, 28), new Vector2(32 + side * 30 * spread, 16 + flap * 3 + (state == 1 ? 10 : 0)), 15 * widthScale,
                    Outline, Navy, Gold, Yellow, random, -side * 3f);
                canvas.Feather(new Vector2(32 + side * 4, 32), new Vector2(32 + side * 27 * spread, 35 - flap * 2), 14 * widthScale,
                    Outline, GoldDark, Gold, White, random, side * 2f);
                canvas.Feather(new Vector2(32 + side * 3, 36), new Vector2(32 + side * 20 * spread, 51), 11 * widthScale,
                    Outline, Navy, GoldDark, Gold, random, side * 2f);
            }

            int[] highlightX = { 8, 13, 18, 7, 14, 11, 56, 51, 46, 57, 50, 54 };
            int[] highlightY = { 10, 16, 22, 28, 34, 41, 12, 19, 25, 31, 39, 45 };
            for (int i = 0; i < highlightX.Length; i++) {
                canvas.Put(highlightX[i], highlightY[i], i % 3 == 0 ? White : Yellow);
                canvas.Put(highlightX[i] + (highlightX[i] < 32 ? 1 : -1), highlightY[i], Gold);
            }

            canvas.Ellipse(32, 39, 8, 13, Outline, random, 0.12f);
            canvas.Ellipse(32, 38, 6, 11, Navy, random, 0.10f);
            canvas.Ellipse(31, 36, 4, 8, Blue, random, 0.08f);
            for (int y = 38; y < 58; y++) {
                int half = Math.Max(1, (int)(6 - (y - 38) * 0.32f));
                for (int x = 32 - half; x <= 32 + half; x++) {
                    if (random.NextDouble() > 0.12) {
                        canvas.Put(x, y, x == 32 - half || x == 32 + half ? Outline : Navy);
                    }
                }
                if (y % 4 == 0) {
                    canvas.Put(32 - half + 1, y, Gold);
                    canvas.Put(32 + half - 1, y, GoldDark);
                }
            }

            for (int side = -1; side <= 1; side += 2) {
                canvas.Ellipse(32 + side * 4, 55, 3, 4, Outline, random, 0.10f);
                canvas.Ellipse(32 + side * 4, 54, 2, 3, GoldDark, random, 0.08f);
                canvas.Put(32 + side * 4, 58, Gold);
                canvas.Ellipse(32 + side * 8, 25, 4, 3, Outline, random, 0.08f);
                canvas.Ellipse(32 + side * 8, 25, 3, 2, Gold, random, 0.06f);
                canvas.Feather(new Vector2(32 + side * 8, 30), new Vector2(32 + side * 16, 37), 6,
                    Outline, GoldDark, Gold, Yellow, random, side * 1.5f);
            }

            float coreScale = state >= 2 ? 1.25f : 1f;
            canvas.Ellipse(32, 27, 7 * coreScale, 9 * coreScale, Outline, random, 0.08f);
            canvas.Ellipse(32, 27, 5 * coreScale, 7 * coreScale, GoldDark, random, 0.06f);
            canvas.Ellipse(32, 27, 3 * coreScale, 5 * coreScale, Cyan, random, 0.04f);
            canvas.Ellipse(32, 26, 2 * coreScale, 3 * coreScale, White);
            int[] coreX = { 27, 37, 26, 38, 29, 35 };
            int[] coreY = { 23, 23, 29, 29, 34, 34 };
            for (int i = 0; i < coreX.Length; i++) {
                canvas.Put(coreX[i], coreY[i], Yellow);
            }

            canvas.Ellipse(32, 15, 5, 6, Outline, random, 0.05f);
            canvas.Ellipse(32, 15, 4, 5, Gold, random, 0.04f);
            canvas.Ellipse(31, 14, 2, 3, Yellow);
            canvas.Put(29, 15, Outline);
            canvas.Put(35, 15, Outline);
            canvas.Put(30, 15, Ice);
            canvas.Put(34, 15, Ice);
            int[] crownX = { 27, 29, 32, 35, 37 };
            int[] crownY = { 10, 8, 7, 8, 10 };
            for (int i = 0; i < crownX.Length; i++) {
                canvas.Put(crownX[i], crownY[i], Outline);
                canvas.Put(crownX[i], crownY[i] - 1, Yellow);
            }

            float ringOffset = animation * 0.22f + state * 0.15f;
            for (int i = 0; i < 18; i++) {
                float angle = i * MathHelper.TwoPi / 18 + ringOffset;
                float radius = 21 + i % 3;
                int x = (int)Math.Round(32 + Math.Cos(angle) * radius);
                int y = (int)Math.Round(29 + Math.Sin(angle) * radius);
                if (i % 4 != 0) {
                    canvas.Put(x, y, i % 2 == 0 ? Gold : Cyan);
                }
                if (i % 5 == 0) {
                    canvas.Put(x + 1, y, Violet);
                }
            }

            for (int i = 0; i < 8; i++) {
                float angle = i * MathHelper.TwoPi / 8 - ringOffset * 0.5f;
                int x = (int)Math.Round(32 + Math.Cos(angle) * 16);
                int y = (int)Math.Round(24 + Math.Sin(angle) * 16);
                canvas.Put(x, y, Outline);
                canvas.Put(x + 1, y, Gold);
                canvas.Put(x, y + 1, Yellow);
                canvas.Put(x + 1, y + 1, Outline);
            }

            canvas.Arc(32, 7, 10, 3.35f, 5.95f, Yellow, random, 0.22f);
            canvas.Arc(32, 7, 12, 3.55f, 4.45f, White, random, 0.30f);
            int[] sparkX = { 16, 48, 12, 52, 18, 46, 23, 42 };
            int[] sparkY = { 9, 8, 19, 18, 54, 55, 4, 3 };
            for (int i = 0; i < sparkX.Length; i++) {
                canvas.Put(sparkX[i], sparkY[i], (sparkX[i] + sparkY[i] + animation) % 3 == 0 ? Cyan : White);
            }

            if (state == 1) {
                for (int i = 0; i < 6; i++) {
                    canvas.Put(3 + i * 3, 18 + i * 5, i % 2 == 0 ? Gold : Cyan);
                    canvas.Put(60 - i * 3, 18 + i * 5, i % 2 == 0 ? Yellow : Violet);
                }
            }

            return canvas;
        }

        private static Texture2D CreateSolarSpear() {
            PixelCanvas[] frames = new PixelCanvas[4];
            for (int i = 0; i < frames.Length; i++) {
                frames[i] = DrawSolarSpear(i);
            }

            return MakeSheet(frames);
        }

        private static PixelCanvas DrawSolarSpear(int frame) {
            PixelCanvas canvas = new PixelCanvas(32, 32);
            Random random = new Random(9100 + frame);
            canvas.Feather(new Vector2(7, 16), new Vector2(27, 16), 15,
                Outline, GoldDark, Gold, Yellow, random, (frame - 1.5f) * 0.6f);
            canvas.Feather(new Vector2(10, 16), new Vector2(25, 16), 9,
                Outline, Cyan, Ice, White, random, (1.5f - frame) * 0.35f, false);
            Vector2[] sparks = {
                new Vector2(4, 13), new Vector2(3, 17), new Vector2(6, 20),
                new Vector2(8, 11), new Vector2(22, 12), new Vector2(25, 19)
            };
            foreach (Vector2 spark in sparks) {
                canvas.Put((int)spark.X, (int)spark.Y, Gold);
            }
            for (int i = 0; i < 3 + frame % 2; i++) {
                canvas.Put(2 + i * 2, 15 + i % 2 * 3, i % 2 == 0 ? Cyan : GoldDark);
            }

            return canvas;
        }

        private static Texture2D CreatePyroBolt() {
            PixelCanvas[] frames = new PixelCanvas[4];
            for (int i = 0; i < frames.Length; i++) {
                frames[i] = DrawPyroBolt(i);
            }

            return MakeSheet(frames);
        }

        private static PixelCanvas DrawPyroBolt(int frame) {
            PixelCanvas canvas = new PixelCanvas(32, 32);
            Random random = new Random(9200 + frame);
            float[] endY = { 10, 16, 22 };
            float[] widths = { 5, 7, 5 };
            for (int i = 0; i < 3; i++) {
                canvas.Feather(new Vector2(18, 16), new Vector2(3 + i * 2, endY[i]), widths[i],
                    Outline, RedDark, Orange, Yellow, random, (frame - 1.5f) * (i - 1) * 0.8f);
            }
            canvas.Ellipse(21, 16, 9, 9, Outline, random, 0.12f);
            canvas.Ellipse(21, 16, 7, 7, Orange, random, 0.10f);
            canvas.Ellipse(21, 16, 4, 4, Yellow, random, 0.06f);
            canvas.Ellipse(21, 16, 2, 2, White);
            Vector2[] sparks = {
                new Vector2(14, 8), new Vector2(27, 9), new Vector2(29, 20),
                new Vector2(15, 25), new Vector2(25, 27)
            };
            foreach (Vector2 spark in sparks) {
                canvas.Put((int)spark.X, (int)spark.Y, ((int)spark.X + frame) % 2 == 0 ? Yellow : Orange);
            }

            return canvas;
        }

        private static Texture2D CreateExplosion() {
            PixelCanvas[] frames = new PixelCanvas[6];
            for (int i = 0; i < frames.Length; i++) {
                frames[i] = DrawExplosion(i);
            }

            return MakeSheet(frames);
        }

        private static PixelCanvas DrawExplosion(int frame) {
            PixelCanvas canvas = new PixelCanvas(48, 48);
            Random random = new Random(9400 + frame);
            float progress = frame / 5f;
            float radius = 5 + progress * 17;
            Color fade = new Color(255, 255, 255, (byte)Math.Max(0, Math.Min(255, 255 - frame * 32)));
            canvas.Arc(24, 24, radius, 0, MathHelper.TwoPi, frame % 2 == 0 ? Gold : Orange, random, 0.32f);
            canvas.Arc(24, 24, radius * 0.72f, 0, MathHelper.TwoPi, Yellow, random, 0.38f);
            if (frame < 3) {
                canvas.Ellipse(24, 24, 7 - frame, 7 - frame, White, random, 0.08f);
            }
            for (int i = 0; i < 20; i++) {
                float angle = i * MathHelper.TwoPi / 20 + frame * 0.17f;
                float distance = radius + 3 + random.Next(0, 7);
                int x = (int)Math.Round(24 + Math.Cos(angle) * distance);
                int y = (int)Math.Round(24 + Math.Sin(angle) * distance);
                canvas.Put(x, y, i % 3 == 0 ? White : fade);
                if (i % 4 == 0) {
                    canvas.Put(x + 1, y, Gold);
                }
            }

            return canvas;
        }

        private static Texture2D CreateParticle() {
            PixelCanvas canvas = new PixelCanvas(8, 8);
            canvas.Put(3, 1, Gold);
            canvas.Put(4, 1, Yellow);
            canvas.Put(2, 2, Gold);
            canvas.Put(3, 2, White);
            canvas.Put(4, 2, White);
            canvas.Put(5, 2, Gold);
            canvas.Put(1, 3, GoldDark);
            canvas.Put(2, 3, Yellow);
            canvas.Put(3, 3, White);
            canvas.Put(4, 3, White);
            canvas.Put(5, 3, Yellow);
            canvas.Put(6, 3, GoldDark);
            canvas.Put(2, 4, Yellow);
            canvas.Put(3, 4, White);
            canvas.Put(4, 4, White);
            canvas.Put(5, 4, Yellow);
            canvas.Put(3, 5, Gold);
            canvas.Put(4, 5, Gold);
            canvas.Put(3, 6, GoldDark);
            canvas.Put(4, 6, GoldDark);
            return canvas.ToTexture();
        }

        private sealed class PixelCanvas
        {
            public readonly int Width;
            public readonly int Height;
            public readonly Color[] Pixels;

            public PixelCanvas(int width, int height) {
                Width = width;
                Height = height;
                Pixels = new Color[width * height];
            }

            public void Put(int x, int y, Color color) {
                if (x >= 0 && x < Width && y >= 0 && y < Height) {
                    Pixels[y * Width + x] = color;
                }
            }

            public void Ellipse(float centerX, float centerY, float radiusX, float radiusY, Color color, Random random = null, float jagged = 0f) {
                for (int y = Math.Max(0, (int)(centerY - radiusY - 2)); y < Math.Min(Height, (int)(centerY + radiusY + 3)); y++) {
                    for (int x = Math.Max(0, (int)(centerX - radiusX - 2)); x < Math.Min(Width, (int)(centerX + radiusX + 3)); x++) {
                        double dx = (x - centerX) / Math.Max(radiusX, 0.1f);
                        double dy = (y - centerY) / Math.Max(radiusY, 0.1f);
                        double threshold = 1 + (random == null ? 0 : (random.NextDouble() * 2 - 1) * jagged);
                        if (dx * dx + dy * dy <= threshold) {
                            Put(x, y, color);
                        }
                    }
                }
            }

            public void Feather(Vector2 start, Vector2 end, float width, Color outline, Color dark, Color mid, Color light,
                Random random, float curve = 0f, bool outlineEnabled = true) {
                float dx = end.X - start.X;
                float dy = end.Y - start.Y;
                float length = Math.Max(1, (float)Math.Sqrt(dx * dx + dy * dy));
                float normalX = -dy / length;
                float normalY = dx / length;
                int steps = Math.Max(2, (int)(length * 2));
                for (int step = 0; step <= steps; step++) {
                    float t = step / (float)steps;
                    float bend = (float)Math.Sin(t * Math.PI) * curve;
                    float centerX = start.X + dx * t + normalX * bend + (float)(random.NextDouble() * 0.36 - 0.18);
                    float centerY = start.Y + dy * t + normalY * bend + (float)(random.NextDouble() * 0.36 - 0.18);
                    float taper = (float)Math.Pow(Math.Sin(Math.PI * (0.08 + 0.92 * t)), 0.65);
                    float half = Math.Max(0.45f, width * taper * 0.5f);
                    int reach = Math.Max(1, (int)Math.Ceiling(half));
                    for (int side = -reach; side <= reach; side++) {
                        float offset = side * 0.90f;
                        int x = (int)Math.Round(centerX + normalX * offset);
                        int y = (int)Math.Round(centerY + normalY * offset);
                        bool edge = Math.Abs(side) == reach;
                        if (edge && random.NextDouble() < 0.10) {
                            continue;
                        }
                        if (edge && outlineEnabled) {
                            Put(x, y, outline);
                        }
                        else if (!edge) {
                            Color color = side < 0 ? dark : mid;
                            if (Math.Abs(side) <= Math.Max(1, reach / 3)) {
                                color = light;
                            }
                            if (random.NextDouble() < 0.08) {
                                color = outline;
                            }
                            Put(x, y, color);
                        }
                    }
                }
            }

            public void Arc(float centerX, float centerY, float radius, float startAngle, float endAngle, Color color,
                Random random, float gap) {
                int steps = Math.Max(8, (int)(radius * 2.5f));
                for (int i = 0; i <= steps; i++) {
                    if (random.NextDouble() < gap) {
                        continue;
                    }
                    float t = i / (float)steps;
                    float angle = startAngle + (endAngle - startAngle) * t;
                    int x = (int)Math.Round(centerX + Math.Cos(angle) * radius);
                    int y = (int)Math.Round(centerY + Math.Sin(angle) * radius);
                    Put(x, y, color);
                }
            }

            public PixelCanvas Upscale(int factor) {
                PixelCanvas result = new PixelCanvas(Width * factor, Height * factor);
                for (int y = 0; y < result.Height; y++) {
                    for (int x = 0; x < result.Width; x++) {
                        result.Put(x, y, Pixels[(y / factor) * Width + x / factor]);
                    }
                }
                return result;
            }

            public Texture2D ToTexture() {
                return CreateTexture(Width, Height, Pixels);
            }
        }
    }
}
