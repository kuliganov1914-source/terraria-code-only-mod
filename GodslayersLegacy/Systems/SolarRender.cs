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
            ribbonEffect?.Dispose();
            ribbonEffect = null;
        }

        internal static void Line(SpriteBatch spriteBatch, Vector2 start, Vector2 end, float width, Color color) {
            Vector2 delta = end - start;
            float length = delta.Length();
            if (length < 0.01f) {
                return;
            }

            spriteBatch.Draw(
                TextureAssets.MagicPixel.Value,
                start,
                null,
                color,
                delta.ToRotation(),
                new Vector2(0f, 0.5f),
                new Vector2(length, width),
                SpriteEffects.None,
                0f);
        }

        internal static void GlowLine(SpriteBatch spriteBatch, Vector2 start, Vector2 end, float width, Color color) {
            Line(spriteBatch, start, end, width * 3f, color * 0.12f);
            Line(spriteBatch, start, end, width * 1.8f, color * 0.28f);
            Line(spriteBatch, start, end, width, color);
        }

        internal static void Ribbon(IList<Vector2> worldPoints, float width, Color color) {
            if (worldPoints == null || worldPoints.Count < 2) {
                return;
            }

            VertexPositionColor[] vertices = new VertexPositionColor[worldPoints.Count * 2];
            for (int i = 0; i < worldPoints.Count; i++) {
                Vector2 previous = worldPoints[Math.Max(0, i - 1)];
                Vector2 next = worldPoints[Math.Min(worldPoints.Count - 1, i + 1)];
                Vector2 direction = (next - previous).SafeNormalize(Vector2.UnitX);
                Vector2 normal = direction.RotatedBy(MathHelper.PiOver2);
                float t = i / (float)(worldPoints.Count - 1);
                float taper = MathHelper.Lerp(0.12f, 1f, t);
                Color vertexColor = color * MathHelper.Lerp(0.12f, 1f, t);
                Vector2 screen = worldPoints[i] - Main.screenPosition;
                vertices[i * 2] = new VertexPositionColor(new Vector3(screen + normal * width * taper, 0f), vertexColor);
                vertices[i * 2 + 1] = new VertexPositionColor(new Vector3(screen - normal * width * taper, 0f), vertexColor);
            }

            GraphicsDevice device = Main.instance.GraphicsDevice;
            bool primitiveBatchStarted = false;
            Main.spriteBatch.End();
            try {
                if (ribbonEffect == null) {
                    ribbonEffect = new BasicEffect(device) {
                        VertexColorEnabled = true,
                        TextureEnabled = false,
                        LightingEnabled = false,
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
