namespace DataPainter;

public static class Encoder
{
    public static Bitmap Encode(Bitmap source, byte[] payload)
    {
       var maxBits = source.Width* source.Height*3;
       var maxBytes = maxBits / 8;

        if (payload.Length > maxBytes)
            throw new Exception("File is larger than the image");

        int byteIndex = 0;
        int bitIndex = 7;

        for(int y=0; y<source.Height; y++)
        {
            for (int x = 0; x < source.Width; x++)
            {
                Color pixel = source.GetPixel(x, y);
                int[] channels = { pixel.R, pixel.G, pixel.B };

                for(int i = 0; i<3; i++)
                {
                    channels[i] = (channels[i] & 0xFE) | ((payload[byteIndex] >> bitIndex) & 1);

                    bitIndex--;
                    if (bitIndex < 0)
                    {
                        bitIndex = 7;
                        byteIndex++;
                        if (byteIndex >= payload.Length)
                            break;
                    }
                }

                source.SetPixel(x, y, Color.FromArgb(
                    channels[0],
                    channels[1],
                    channels[2]
                    ));

                if (byteIndex >= payload.Length)
                    break;
            }
            if (byteIndex >= payload.Length)
                break;
        }

        return source;
    }
}