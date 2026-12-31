using UnityEngine;

namespace FizzForever.Utils
{
    /// <summary>
    /// Every sprite used by the game is generated procedurally at runtime so the
    /// project ships without any imported art assets. Sprites are cached and
    /// only built once per session.
    /// </summary>
    public static class SpriteFactory
    {
        public const float PixelsPerUnit = 64f;

        /// <summary>Edge length of the solid white sprite, in pixels.</summary>
        private const int WhitePixelSize = 8;

        private static Sprite _white;
        private static Sprite _rounded;
        private static Sprite _circle;
        private static Sprite _ring;
        private static Sprite _glow;
        private static Sprite _shadow;
        private static Sprite _spark;
        private static Sprite _slash;
        private static Sprite _shark;
        private static Sprite _bubble;
        private static Sprite _gem;
        private static Sprite _arrow;
        private static Sprite _fish;
        private static Sprite _blob;
        private static Sprite _brute;
        private static Sprite _caster;
        private static Sprite _boss;

        /// <summary>Plain white sprite, used for UI fills and solid quads.</summary>
        public static Sprite White
        {
            get
            {
                if (_white == null) _white = CreateSolid(WhitePixelSize, Color.white);
                return _white;
            }
        }

        /// <summary>
        /// Size of the white sprite in world units. The sprite is a solid
        /// square, so a single stretched copy of it covers any area.
        /// </summary>
        public static float WhiteSize => WhitePixelSize / PixelsPerUnit;

        /// <summary>Rounded white square, used for UI panels and buttons.</summary>
        public static Sprite Rounded
        {
            get
            {
                if (_rounded == null) _rounded = CreateRoundedRect(32, 8f, Color.white);
                return _rounded;
            }
        }

        /// <summary>Soft white circle with an outline, the base body sprite.</summary>
        public static Sprite Circle
        {
            get
            {
                if (_circle == null) _circle = CreateBody(64, new Color(0.36f, 0.78f, 0.98f), new Color(0.16f, 0.36f, 0.62f));
                return _circle;
            }
        }

        /// <summary>Hollow circle used for projectiles and shockwaves.</summary>
        public static Sprite Ring
        {
            get
            {
                if (_ring == null) _ring = CreateRing(48, 6f, Color.white);
                return _ring;
            }
        }

        /// <summary>Radial gradient used for glows, auras and hit flashes.</summary>
        public static Sprite Glow
        {
            get
            {
                if (_glow == null) _glow = CreateGlow(64, Color.white);
                return _glow;
            }
        }

        /// <summary>Flat ellipse used as a ground shadow.</summary>
        public static Sprite Shadow
        {
            get
            {
                if (_shadow == null) _shadow = CreateShadow(64, 32);
                return _shadow;
            }
        }

        /// <summary>Four pointed star used for particles and crits.</summary>
        public static Sprite Spark
        {
            get
            {
                if (_spark == null) _spark = CreateSpark(48, Color.white);
                return _spark;
            }
        }

        /// <summary>The crescent used when the player strikes an enemy.</summary>
        public static Sprite Slash
        {
            get
            {
                if (_slash == null) _slash = CreateSlash(96);
                return _slash;
            }
        }

        /// <summary>The shark of the ultimate ability.</summary>
        public static Sprite Shark
        {
            get
            {
                if (_shark == null) _shark = CreateShark(128);
                return _shark;
            }
        }

        /// <summary>The bubble used for the shield effect.</summary>
        public static Sprite Bubble
        {
            get
            {
                if (_bubble == null) _bubble = CreateBubble(96);
                return _bubble;
            }
        }

        /// <summary>Green experience gem.</summary>
        public static Sprite Gem
        {
            get
            {
                if (_gem == null) _gem = CreateGem(32);
                return _gem;
            }
        }

        /// <summary>Simple triangle pointer used by the joystick handle.</summary>
        public static Sprite Arrow
        {
            get
            {
                if (_arrow == null) _arrow = CreateArrow(32);
                return _arrow;
            }
        }

        /// <summary>The player character: a small blue fish.</summary>
        public static Sprite Fish
        {
            get
            {
                if (_fish == null) _fish = CreateFish(96, 72);
                return _fish;
            }
        }

        /// <summary>Generic enemy blob with eyes.</summary>
        public static Sprite Blob
        {
            get
            {
                if (_blob == null) _blob = CreateCharacter(64, new Color(0.92f, 0.33f, 0.36f), new Color(0.55f, 0.12f, 0.18f), 2);
                return _blob;
            }
        }

        /// <summary>Armoured brute enemy.</summary>
        public static Sprite Brute
        {
            get
            {
                if (_brute == null) _brute = CreateCharacter(80, new Color(0.62f, 0.42f, 0.78f), new Color(0.29f, 0.16f, 0.42f), 2);
                return _brute;
            }
        }

        /// <summary>Ranged caster enemy.</summary>
        public static Sprite Caster
        {
            get
            {
                if (_caster == null) _caster = CreateCharacter(64, new Color(0.42f, 0.85f, 0.72f), new Color(0.13f, 0.42f, 0.36f), 2);
                return _caster;
            }
        }

        /// <summary>Boss enemy, spiky with a crown.</summary>
        public static Sprite Boss
        {
            get
            {
                if (_boss == null) _boss = CreateCharacter(128, new Color(0.85f, 0.55f, 0.18f), new Color(0.38f, 0.18f, 0.05f), 2);
                return _boss;
            }
        }

        // ------------------------------------------------------------------ //
        // Public creation helpers
        // ------------------------------------------------------------------ //

        /// <summary>Creates a plain coloured square sprite.</summary>
        public static Sprite CreateSolid(int size, Color color)
        {
            PixelCanvas canvas = new PixelCanvas(size, size);
            canvas.Rect(0f, 0f, size, size, color);

            Texture2D texture = canvas.ToTexture();
            texture.wrapMode = TextureWrapMode.Repeat;

            Sprite sprite = Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f),
                PixelsPerUnit, 0, SpriteMeshType.FullRect);
            sprite.name = "FizzForever_solid";
            return sprite;
        }

        /// <summary>Creates a rounded rectangle sprite.</summary>
        public static Sprite CreateRoundedRect(int size, float radius, Color color)
        {
            PixelCanvas canvas = new PixelCanvas(size, size);
            canvas.RoundedRect(1f, 1f, size - 2f, size - 2f, radius, color);
            return Build(canvas, "rounded");
        }

        /// <summary>Creates a hollow ring sprite.</summary>
        public static Sprite CreateRing(int size, float thickness, Color color)
        {
            PixelCanvas canvas = new PixelCanvas(size, size);
            float c = size * 0.5f;
            float outer = c - 1f;
            float inner = outer - thickness;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = x + 0.5f - c;
                    float dy = y + 0.5f - c;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    float a = Mathf.Clamp01((outer - d) / 1.5f) * Mathf.Clamp01((d - inner) / 1.5f);
                    if (a <= 0f) continue;
                    Color col = color;
                    col.a *= a;
                    canvas.Blend(x, y, col);
                }
            }
            return Build(canvas, "ring");
        }

        /// <summary>Creates a soft radial glow sprite.</summary>
        public static Sprite CreateGlow(int size, Color color)
        {
            PixelCanvas canvas = new PixelCanvas(size, size);
            float c = size * 0.5f;
            float radius = c - 1f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = x + 0.5f - c;
                    float dy = y + 0.5f - c;
                    float d = Mathf.Sqrt(dx * dx + dy * dy) / radius;
                    float a = Mathf.Clamp01(1f - d);
                    a *= a;
                    if (a <= 0f) continue;
                    Color col = color;
                    col.a *= a;
                    canvas.Blend(x, y, col);
                }
            }
            return Build(canvas, "glow");
        }

        /// <summary>Creates a flat elliptical shadow sprite.</summary>
        public static Sprite CreateShadow(int width, int height)
        {
            PixelCanvas canvas = new PixelCanvas(width, height);
            canvas.SoftEllipse(width * 0.5f, height * 0.5f, width * 0.5f - 1f, height * 0.5f - 1f, new Color(0f, 0f, 0f, 0.45f));
            return Build(canvas, "shadow");
        }

        /// <summary>Creates a four pointed spark sprite.</summary>
        public static Sprite CreateSpark(int size, Color color)
        {
            PixelCanvas canvas = new PixelCanvas(size, size);
            float c = size * 0.5f;
            float r = size * 0.48f;
            Vector2[] points =
            {
                new Vector2(c, c - r),
                new Vector2(c + r * 0.22f, c - r * 0.22f),
                new Vector2(c + r, c),
                new Vector2(c + r * 0.22f, c + r * 0.22f),
                new Vector2(c, c + r),
                new Vector2(c - r * 0.22f, c + r * 0.22f),
                new Vector2(c - r, c),
                new Vector2(c - r * 0.22f, c - r * 0.22f)
            };
            canvas.Convex(points, color);
            return Build(canvas, "spark");
        }

        /// <summary>Creates the experience gem sprite.</summary>
        public static Sprite CreateGem(int size)
        {
            PixelCanvas canvas = new PixelCanvas(size, size);
            float c = size * 0.5f;
            float r = size * 0.46f;
            Vector2[] diamond =
            {
                new Vector2(c, c - r),
                new Vector2(c + r * 0.72f, c),
                new Vector2(c, c + r),
                new Vector2(c - r * 0.72f, c)
            };
            canvas.Convex(diamond, new Color(0.36f, 0.95f, 0.55f));
            canvas.Convex(new[]
            {
                new Vector2(c, c - r * 0.7f),
                new Vector2(c + r * 0.3f, c - r * 0.05f),
                new Vector2(c, c + r * 0.25f),
                new Vector2(c - r * 0.3f, c - r * 0.05f)
            }, new Color(0.75f, 1f, 0.85f, 0.85f));
            return Build(canvas, "gem");
        }

        /// <summary>Creates the small triangle used by the virtual joystick.</summary>
        public static Sprite CreateArrow(int size)
        {
            PixelCanvas canvas = new PixelCanvas(size, size);
            float c = size * 0.5f;
            float r = size * 0.42f;
            canvas.Convex(new[]
            {
                new Vector2(c, c + r),
                new Vector2(c + r, c - r),
                new Vector2(c - r, c - r)
            }, Color.white);
            return Build(canvas, "arrow");
        }

        /// <summary>Creates the crescent used for the melee slash.</summary>
        public static Sprite CreateSlash(int size)
        {
            PixelCanvas canvas = new PixelCanvas(size, size);
            float c = size * 0.5f;
            float outer = size * 0.46f;
            float inner = size * 0.24f;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = x + 0.5f - c;
                    float dy = y + 0.5f - c;
                    float distance = Mathf.Sqrt(dx * dx + dy * dy);
                    float angle = Mathf.Atan2(dy, dx);

                    // Only the upper right quarter of the ring is drawn.
                    if (angle < 0.15f || angle > 1.45f) continue;

                    float alpha = Mathf.Clamp01((outer - distance) / 2f) * Mathf.Clamp01((distance - inner) / 2f);
                    alpha *= Mathf.Sin(Mathf.InverseLerp(0.15f, 1.45f, angle));
                    if (alpha <= 0f) continue;

                    canvas.Blend(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }

            return Build(canvas, "slash");
        }

        /// <summary>Creates the shark that erupts during the ultimate.</summary>
        public static Sprite CreateShark(int size)
        {
            PixelCanvas canvas = new PixelCanvas(size, size);
            float c = size * 0.5f;
            float r = size * 0.42f;

            canvas.Ellipse(c, c - r * 0.25f, r * 0.9f, r * 0.62f, new Color(0.22f, 0.25f, 0.34f, 1f));

            // Dorsal fin
            canvas.Convex(new[]
            {
                new Vector2(c - r * 0.1f, c + r * 0.25f),
                new Vector2(c + r * 0.25f, c + r * 1.05f),
                new Vector2(c + r * 0.55f, c + r * 0.2f)
            }, new Color(0.3f, 0.34f, 0.45f, 1f));

            // Tail
            canvas.Convex(new[]
            {
                new Vector2(c - r * 0.85f, c - r * 0.3f),
                new Vector2(c - r * 1.35f, c + r * 0.15f),
                new Vector2(c - r * 1.35f, c - r * 0.75f)
            }, new Color(0.22f, 0.25f, 0.34f, 1f));

            // Jaws
            canvas.Convex(new[]
            {
                new Vector2(c + r * 0.55f, c - r * 0.15f),
                new Vector2(c + r * 1.25f, c - r * 0.05f),
                new Vector2(c + r * 0.75f, c - r * 0.6f)
            }, new Color(0.85f, 0.9f, 1f, 1f));

            // Teeth
            for (int i = 0; i < 4; i++)
            {
                float t = i / 4f;
                float x = Mathf.Lerp(c + r * 0.62f, c + r * 1.05f, t);
                float y = Mathf.Lerp(c - r * 0.12f, c - r * 0.28f, t);
                canvas.Convex(new[]
                {
                    new Vector2(x, y),
                    new Vector2(x + r * 0.1f, y),
                    new Vector2(x + r * 0.05f, y - r * 0.22f)
                }, Color.white);
            }

            // Eye
            canvas.Disc(c + r * 0.25f, c + r * 0.28f, r * 0.16f, Color.white);
            canvas.Disc(c + r * 0.28f, c + r * 0.28f, r * 0.08f, new Color(0.9f, 0.2f, 0.2f));

            return Build(canvas, "shark");
        }

        /// <summary>Creates the bubble used for the shield effect.</summary>
        public static Sprite CreateBubble(int size)
        {
            PixelCanvas canvas = new PixelCanvas(size, size);
            float c = size * 0.5f;
            float r = size * 0.47f;

            canvas.Disc(c, c, r, new Color(0.6f, 1f, 0.85f, 0.16f));

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = x + 0.5f - c;
                    float dy = y + 0.5f - c;
                    float distance = Mathf.Sqrt(dx * dx + dy * dy);
                    float alpha = Mathf.Clamp01((r - distance) / 2f) * Mathf.Clamp01((distance - (r - 4f)) / 2f);
                    if (alpha <= 0f) continue;
                    canvas.Blend(x, y, new Color(0.75f, 1f, 0.92f, alpha * 0.9f));
                }
            }

            return Build(canvas, "bubble");
        }

        /// <summary>Creates the playable fish character.</summary>
        public static Sprite CreateFish(int width, int height)
        {
            PixelCanvas canvas = new PixelCanvas(width, height);
            float bodyCx = width * 0.58f;
            float bodyCy = height * 0.5f;
            float bodyRx = width * 0.34f;
            float bodyRy = height * 0.33f;

            Color body = new Color(0.36f, 0.78f, 0.98f);
            Color dark = new Color(0.13f, 0.35f, 0.62f);
            Color belly = new Color(0.78f, 0.94f, 1f);

            // Tail
            canvas.Convex(new[]
            {
                new Vector2(bodyCx - bodyRx * 0.75f, bodyCy),
                new Vector2(width * 0.06f, height * 0.88f),
                new Vector2(width * 0.16f, bodyCy),
                new Vector2(width * 0.06f, height * 0.12f)
            }, dark);

            // Dorsal + ventral fins
            canvas.Convex(new[]
            {
                new Vector2(bodyCx - bodyRx * 0.15f, bodyCy + bodyRy * 0.85f),
                new Vector2(bodyCx + bodyRx * 0.25f, bodyCy + bodyRy * 0.95f),
                new Vector2(bodyCx + bodyRx * 0.45f, bodyCy + bodyRy * 0.7f)
            }, dark);
            canvas.Convex(new[]
            {
                new Vector2(bodyCx - bodyRx * 0.2f, bodyCy - bodyRy * 0.85f),
                new Vector2(bodyCx + bodyRx * 0.2f, bodyCy - bodyRy * 0.95f),
                new Vector2(bodyCx + bodyRx * 0.35f, bodyCy - bodyRy * 0.7f)
            }, dark);

            // Body
            canvas.Ellipse(bodyCx, bodyCy, bodyRx, bodyRy, body);
            canvas.Ellipse(bodyCx - bodyRx * 0.05f, bodyCy - bodyRy * 0.42f, bodyRx * 0.82f, bodyRy * 0.5f, belly);

            // Eyes
            canvas.Disc(bodyCx + bodyRx * 0.36f, bodyCy + bodyRy * 0.3f, bodyRy * 0.32f, Color.white);
            canvas.Disc(bodyCx + bodyRx * 0.42f, bodyCy + bodyRy * 0.3f, bodyRy * 0.16f, new Color(0.08f, 0.1f, 0.16f));
            canvas.Disc(bodyCx + bodyRx * 0.02f, bodyCy + bodyRy * 0.34f, bodyRy * 0.26f, Color.white);
            canvas.Disc(bodyCx + bodyRx * 0.07f, bodyCy + bodyRy * 0.34f, bodyRy * 0.13f, new Color(0.08f, 0.1f, 0.16f));

            return Build(canvas, "fish");
        }

        /// <summary>Creates a blob creature with eyes and a darker belly.</summary>
        public static Sprite CreateCharacter(int size, Color body, Color shade, int eyes)
        {
            PixelCanvas canvas = new PixelCanvas(size, size);
            float c = size * 0.5f;
            float r = size * 0.46f;

            // Spiky silhouette for the bigger creatures.
            if (size >= 100)
            {
                Vector2[] spikes = new Vector2[12];
                for (int i = 0; i < spikes.Length; i++)
                {
                    float a = (Mathf.PI * 2f * i / spikes.Length) + Mathf.PI * 0.5f;
                    float inner = r * 0.86f;
                    float outer = r * (i % 2 == 0 ? 1.22f : 0.98f);
                    spikes[i] = new Vector2(c + Mathf.Cos(a) * outer, c + Mathf.Sin(a) * outer);
                    if (i % 2 == 1)
                    {
                        float a2 = a + Mathf.PI / spikes.Length;
                        spikes[i] = new Vector2(c + Mathf.Cos(a2) * inner, c + Mathf.Sin(a2) * inner);
                    }
                }
                canvas.Convex(spikes, shade);
            }

            canvas.Disc(c, c, r, body);
            canvas.Ellipse(c, c - r * 0.35f, r * 0.85f, r * 0.55f, shade);
            canvas.Disc(c - r * 0.28f, c + r * 0.35f, r * 0.3f, new Color(1f, 1f, 1f, 0.18f));

            float eyeR = r * 0.24f;
            float eyeOffset = r * 0.34f;
            float eyeY = c + r * 0.12f;
            for (int i = 0; i < eyes; i++)
            {
                float sign = eyes == 1 ? 0f : (i == 0 ? -1f : 1f);
                float ex = c + sign * eyeOffset;
                canvas.Disc(ex, eyeY, eyeR, Color.white);
                canvas.Disc(ex + sign * eyeR * 0.22f, eyeY, eyeR * 0.52f, new Color(0.08f, 0.08f, 0.12f));
            }

            // Grumpy mouth
            canvas.Rect(c - r * 0.22f, c - r * 0.42f, c + r * 0.22f, c - r * 0.34f, new Color(0.08f, 0.08f, 0.12f, 0.65f));

            return Build(canvas, "character");
        }

        /// <summary>Creates a plain round body sprite with a darker rim.</summary>
        public static Sprite CreateBody(int size, Color body, Color rim)
        {
            PixelCanvas canvas = new PixelCanvas(size, size);
            float c = size * 0.5f;
            float r = size * 0.48f;
            canvas.Disc(c, c, r, rim);
            canvas.Disc(c, c, r * 0.92f, body);
            canvas.Disc(c - r * 0.25f, c + r * 0.28f, r * 0.28f, new Color(1f, 1f, 1f, 0.22f));
            return Build(canvas, "body");
        }

        private static Sprite Build(PixelCanvas canvas, string name)
        {
            Texture2D texture = canvas.ToTexture();
            texture.name = "FizzForever_" + name;
            Sprite sprite = Sprite.Create(
                texture,
                new Rect(0f, 0f, canvas.Width, canvas.Height),
                new Vector2(0.5f, 0.5f),
                PixelsPerUnit,
                0,
                SpriteMeshType.FullRect);
            sprite.name = "FizzForever_" + name;
            return sprite;
        }

        // ------------------------------------------------------------------ //
        // Tiny software canvas used by the sprite generators
        // ------------------------------------------------------------------ //
        private sealed class PixelCanvas
        {
            private readonly Color[] _pixels;

            public int Width { get; }
            public int Height { get; }

            public PixelCanvas(int width, int height)
            {
                Width = width;
                Height = height;
                _pixels = new Color[width * height];
            }

            public void Blend(int x, int y, Color color)
            {
                if (x < 0 || y < 0 || x >= Width || y >= Height) return;
                float alpha = color.a;
                if (alpha <= 0f) return;
                int index = y * Width + x;
                Color dst = _pixels[index];
                float outAlpha = alpha + dst.a * (1f - alpha);
                if (outAlpha <= 0.0001f)
                {
                    _pixels[index] = Color.clear;
                    return;
                }

                float r = (color.r * alpha + dst.r * dst.a * (1f - alpha)) / outAlpha;
                float g = (color.g * alpha + dst.g * dst.a * (1f - alpha)) / outAlpha;
                float b = (color.b * alpha + dst.b * dst.a * (1f - alpha)) / outAlpha;
                _pixels[index] = new Color(r, g, b, outAlpha);
            }

            public void Rect(float x0, float y0, float x1, float y1, Color color)
            {
                int minX = Mathf.FloorToInt(Mathf.Min(x0, x1));
                int maxX = Mathf.CeilToInt(Mathf.Max(x0, x1));
                int minY = Mathf.FloorToInt(Mathf.Min(y0, y1));
                int maxY = Mathf.CeilToInt(Mathf.Max(y0, y1));
                for (int y = minY; y <= maxY; y++)
                {
                    for (int x = minX; x <= maxX; x++) Blend(x, y, color);
                }
            }

            public void Disc(float cx, float cy, float radius, Color color)
            {
                Ellipse(cx, cy, radius, radius, color);
            }

            public void Ellipse(float cx, float cy, float rx, float ry, Color color)
            {
                int minX = Mathf.FloorToInt(cx - rx - 2f);
                int maxX = Mathf.CeilToInt(cx + rx + 2f);
                int minY = Mathf.FloorToInt(cy - ry - 2f);
                int maxY = Mathf.CeilToInt(cy + ry + 2f);
                for (int y = minY; y <= maxY; y++)
                {
                    for (int x = minX; x <= maxX; x++)
                    {
                        float dx = (x + 0.5f - cx) / Mathf.Max(0.0001f, rx);
                        float dy = (y + 0.5f - cy) / Mathf.Max(0.0001f, ry);
                        float d = Mathf.Sqrt(dx * dx + dy * dy);
                        float a = Mathf.Clamp01((1f - d) * Mathf.Min(rx, ry) + 0.5f);
                        if (a <= 0f) continue;
                        Color col = color;
                        col.a *= a;
                        Blend(x, y, col);
                    }
                }
            }

            public void SoftEllipse(float cx, float cy, float rx, float ry, Color color)
            {
                int minX = Mathf.FloorToInt(cx - rx - 2f);
                int maxX = Mathf.CeilToInt(cx + rx + 2f);
                int minY = Mathf.FloorToInt(cy - ry - 2f);
                int maxY = Mathf.CeilToInt(cy + ry + 2f);
                for (int y = minY; y <= maxY; y++)
                {
                    for (int x = minX; x <= maxX; x++)
                    {
                        float dx = (x + 0.5f - cx) / Mathf.Max(0.0001f, rx);
                        float dy = (y + 0.5f - cy) / Mathf.Max(0.0001f, ry);
                        float d = Mathf.Sqrt(dx * dx + dy * dy);
                        float a = Mathf.Clamp01(1f - d);
                        a *= a;
                        if (a <= 0f) continue;
                        Color col = color;
                        col.a *= a;
                        Blend(x, y, col);
                    }
                }
            }

            public void RoundedRect(float x0, float y0, float x1, float y1, float radius, Color color)
            {
                int minX = Mathf.FloorToInt(x0 - 1f);
                int maxX = Mathf.CeilToInt(x1 + 1f);
                int minY = Mathf.FloorToInt(y0 - 1f);
                int maxY = Mathf.CeilToInt(y1 + 1f);
                float cx = Mathf.Clamp(x0 + radius, x0 + radius, x1 - radius);
                float cy = Mathf.Clamp(y0 + radius, y0 + radius, y1 - radius);
                for (int y = minY; y <= maxY; y++)
                {
                    for (int x = minX; x <= maxX; x++)
                    {
                        float px = x + 0.5f;
                        float py = y + 0.5f;
                        float qx = Mathf.Abs(px - cx) - (0.5f * (x1 - x0) - radius);
                        float qy = Mathf.Abs(py - cy) - (0.5f * (y1 - y0) - radius);
                        float outside = Mathf.Sqrt(Mathf.Max(qx, 0f) * Mathf.Max(qx, 0f) + Mathf.Max(qy, 0f) * Mathf.Max(qy, 0f));
                        float inside = Mathf.Min(Mathf.Max(qx, qy), 0f);
                        float dist = outside + inside - radius;
                        float a = Mathf.Clamp01(0.5f - dist);
                        if (a <= 0f) continue;
                        Color col = color;
                        col.a *= a;
                        Blend(x, y, col);
                    }
                }
            }

            /// <summary>Fills a convex polygon (vertices in counter clockwise order).</summary>
            public void Convex(Vector2[] points, Color color)
            {
                if (points == null || points.Length < 3) return;

                float minX = float.MaxValue, minY = float.MaxValue;
                float maxX = float.MinValue, maxY = float.MinValue;
                for (int i = 0; i < points.Length; i++)
                {
                    minX = Mathf.Min(minX, points[i].x);
                    minY = Mathf.Min(minY, points[i].y);
                    maxX = Mathf.Max(maxX, points[i].x);
                    maxY = Mathf.Max(maxY, points[i].y);
                }

                int x0 = Mathf.FloorToInt(minX) - 1;
                int x1 = Mathf.CeilToInt(maxX) + 1;
                int y0 = Mathf.FloorToInt(minY) - 1;
                int y1 = Mathf.CeilToInt(maxY) + 1;

                for (int y = y0; y <= y1; y++)
                {
                    for (int x = x0; x <= x1; x++)
                    {
                        Vector2 p = new Vector2(x + 0.5f, y + 0.5f);
                        float distance = float.MinValue;
                        for (int i = 0; i < points.Length; i++)
                        {
                            Vector2 pa = points[i];
                            Vector2 pb = points[(i + 1) % points.Length];
                            Vector2 edge = pb - pa;
                            float len = edge.magnitude;
                            if (len < 0.0001f) continue;
                            float cross = (edge.x * (p.y - pa.y) - edge.y * (p.x - pa.x)) / len;
                            distance = Mathf.Max(distance, cross);
                        }

                        float alpha = Mathf.Clamp01(0.5f - distance);
                        if (alpha <= 0f) continue;
                        Color col = color;
                        col.a *= alpha;
                        Blend(x, y, col);
                    }
                }
            }

            public Texture2D ToTexture()
            {
                Texture2D texture = new Texture2D(Width, Height, TextureFormat.RGBA32, false);
                texture.SetPixels(_pixels);
                texture.Apply();
                texture.filterMode = FilterMode.Bilinear;
                texture.wrapMode = TextureWrapMode.Clamp;
                return texture;
            }
        }
    }
}
