"""Validate the compact mesh packs before invoking the Android editor."""
import gzip
import io
import struct
from pathlib import Path

root = Path(__file__).resolve().parents[1] / "Assets/Resources"
expected = set("Magnet Balloon Cushion Skates Slipper Star Football Roller Paykan Pride "
               "Motorcycle Bike Barrier Vendor Cart Pot Rugs Wash".split())
models, finishes = set(), set()
total = 0
for path in sorted(root.glob("Market*.bytes")):
    with io.BytesIO(gzip.decompress(path.read_bytes())) as stream:
        def read(fmt):
            layout = struct.Struct("<" + fmt)
            return layout.unpack(stream.read(layout.size))

        for _ in range(read("B")[0]):
            name = stream.read(read("B")[0]).decode("ascii")
            assert name not in models and name in expected, name
            models.add(name)
            pivots = set()
            parts, = read("B")
            assert parts > 0
            for _ in range(parts):
                moving, x, y, z, finish = read("BfffB")
                if moving:
                    pivots.add((x, y, z))
                finishes.add(finish)
                n, = read("I")
                assert 0 < n < 65536
                vertices = stream.read(16 * n)
                for v in struct.iter_unpack("<3h3b2h3B", vertices):
                    assert 0 < sum(c*c for c in v[3:6]) <= 130**2, (name, v)
                size, = read("I")
                assert size > 0 and size % 3 == 0
                assert max(read(f"{size}H")) < n, name
                total += size // 3
            if name in {"Motorcycle", "Bike"}:
                assert len(pivots) == 2, name
        assert not stream.read(1)
assert models == expected and finishes == set(range(7))
for i in range(5):
    image = (root / f"Weave{i}.bytes").read_bytes()
    assert image[:8] == b"\x89PNG\r\n\x1a\n" and struct.unpack(">II", image[16:24]) == (512, 512)
print(f"{len(models)} native models, {total} triangles, 5 textiles validated")
