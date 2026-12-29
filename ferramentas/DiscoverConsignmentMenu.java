// Read-only xrefs for the consignment menu entry in the already analyzed client.
//@category Analysis
import ghidra.app.script.GhidraScript;
import ghidra.program.model.listing.*;
import ghidra.program.model.symbol.*;
import java.io.*;
public class DiscoverConsignmentMenu extends GhidraScript {
    public void run() throws Exception {
        File dir = new File(getScriptArgs()[0]);
        if (dir.exists() || !dir.mkdirs()) throw new IOException("New output directory required");
        try (PrintWriter out = new PrintWriter(new File(dir,"menu-xrefs.tsv"),"UTF-8")) {
            out.println("sha256\t" + currentProgram.getExecutableSHA256());
            DataIterator it = currentProgram.getListing().getDefinedData(true);
            while (it.hasNext()) {
                monitor.checkCancelled(); Data d = it.next(); Object value = d.getValue();
                if (!(value instanceof String)) continue;
                String s = (String)value;
                if (!(s.equals("Btn_OfflineShop") || s.equals("Win_Main4") || s.equals("Win_Main4b") || s.equals("Win_ShopList"))) continue;
                out.println("STRING\t" + d.getAddress() + "\t" + s);
                for (Reference r : getReferencesTo(d.getAddress())) {
                    Function f = getFunctionContaining(r.getFromAddress());
                    out.println("XREF\t" + r.getFromAddress() + "\t" + (f == null ? "-" : f.getEntryPoint()));
                }
            }
        }
    }
}
