using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.GameContent;

namespace GodslayersLegacy.Systems
{
    internal static class SolarRender
    {
        private static BasicEffect ribbonEffect;

        internal static void Unload() {
            BasicEffect effect = ribbonEffect;
            ribbonEffect = null;
            if (effect == null) {
                return;
            }

            if (Program.IsMainThread) {
                effect.Dispose();
            }
            else {
                Main.QueueMainThreadAction(() => effect.Dispose());
            }
        }

        internal static void Line(SpriteBatch spriteBatch, Vector2 worldStart, Vector2 worldEnd, float width, Color color) {
            Vector2 delta = worldEnd - worldStart;
            float length = delta.Length();
            if (length < 0.01f) {
                return;
            }

            spriteBatch.Draw(
                TextureAssets.MagicPixel.Value,
                worldStart - Main.screenPosition,
                null,
                color,
                delta.ToRotation(),
                new Vector2(0f, 0.5f),
                new Vector2(length, width),
                SpriteEffects.None,
                0f);
        }

        internal static void GlowLine(SpriteBatch spriteBatch, Vector2 worldStart, Vector2 worldEnd, float width, Color color) {
            Line(spriteBatch, worldStart, worldEnd, width * 2.5f, color * 0.10f);
            Line(spriteBatch, worldStart, worldEnd, width * 1.5f, color * 0.22f);
            Line(spriteBatch, worldStart, worldEnd, width, color);
        }

        internal static void Ribbon(IList<Vector2> worldPoints, float width, Color color) {
            if (worldPoints == null || worldPoints.Count < 2) {
                return;
            }

            VertexPositionColorTexture[] vertices = new VertexPositionColorTexture[worldPoints.Count * 2];
            for (int i = 0; i < worldPoints.Count; i++) {
                Vector2 previous = worldPoints[Math.Max(0, i - 1)];
                Vector2 next = worldPoints[Math.Min(worldPoints.Count - 1, i + 1)];
                Vector2 direction = (next - previous).SafeNormalize(Vector2.UnitX);
                Vector2 normal = direction.RotatedBy(MathHelper.PiOver2);
                float t = i / (float)(worldPoints.Count - 1);
                float time = Main.GameUpdateCount * 0.12f;
                float wave = 0.72f + 0.28f * (float)Math.Sin(t * 21f + (worldPoints[i].X + worldPoints[i].Y) * 0.035f + time + width);
                float taper = MathHelper.Lerp(0.08f, 1f, t) * wave;
                float light = 0.5f + 0.5f * (float)Math.Sin(t * 17f - time * 1.7f + width * 0.5f);
                Color vertexColor = Color.Lerp(color, Color.White, light * 0.22f) * MathHelper.Lerp(0.08f, 1f, t);
                float ripple = (float)Math.Sin(t * 25f + time * 1.3f + width) * width * 0.18f;
                Vector2 screen = worldPoints[i] - Main.screenPosition + normal * ripple;
                vertices[i * 2] = new VertexPositionColorTexture(
                    new Vector3(screen + normal * width * taper, 0f),
                    vertexColor,
                    new Vector2(t, 0f));
                vertices[i * 2 + 1] = new VertexPositionColorTexture(
                    new Vector3(screen - normal * width * taper, 0f),
                    vertexColor,
                    new Vector2(t, 1f));
            }

            GraphicsDevice device = Main.graphics.GraphicsDevice;
            bool primitiveBatchStarted = false;
            Main.spriteBatch.End();
            try {
                if (ribbonEffect == null) {
                    ribbonEffect = new BasicEffect(device) {
                        VertexColorEnabled = true,
                        TextureEnabled = false,
                        LightingEnabled = false,
                        Texture = TextureAssets.MagicPixel.Value,
                        Projection = Matrix.CreateOrthographicOffCenter(0, Main.screenWidth, Main.screenHeight, 0, -1, 1)
                    };
                }

                ribbonEffect.World = Matrix.Identity;
                ribbonEffect.View = Main.GameViewMatrix.ZoomMatrix;
                ribbonEffect.Projection = Matrix.CreateOrthographicOffCenter(0, Main.screenWidth, Main.screenHeight, 0, -1, 1);
                Main.spriteBatch.Begin(
                    SpriteSortMode.Immediate,
                    BlendState.Additive,
                    SamplerState.PointWrap,
                    DepthStencilState.None,
                    RasterizerState.CullNone,
                    null,
                    Main.GameViewMatrix.TransformationMatrix);
                primitiveBatchStarted = true;
                foreach (EffectPass pass in ribbonEffect.CurrentTechnique.Passes) {
                    pass.Apply();
                    device.DrawUserPrimitives(PrimitiveType.TriangleStrip, vertices, 0, vertices.Length - 2);
                }
            }
            finally {
                if (primitiveBatchStarted) {
                    Main.spriteBatch.End();
                }

                device.BlendState = BlendState.AlphaBlend;
                device.DepthStencilState = DepthStencilState.None;
                device.RasterizerState = Main.Rasterizer;
                Main.spriteBatch.Begin(
                    SpriteSortMode.Deferred,
                    BlendState.AlphaBlend,
                    Main.DefaultSamplerState,
                    DepthStencilState.None,
                    Main.Rasterizer,
                    null,
                    Main.GameViewMatrix.TransformationMatrix);
            }
        }
    }
}
