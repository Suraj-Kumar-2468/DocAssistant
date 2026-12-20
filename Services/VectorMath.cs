public static class VectorMath
{
    public static float CosineSimilarity(float[] a, float[] b)
    {
        float dot = 0, lenA = 0, lenB = 0;
        for (int i = 0; i < a.Length; i++)
        {
            dot  += a[i] * b[i];   // kitna ek hi disha mein
            lenA += a[i] * a[i];
            lenB += b[i] * b[i];
        }
        return dot / (MathF.Sqrt(lenA) * MathF.Sqrt(lenB));
    }
}