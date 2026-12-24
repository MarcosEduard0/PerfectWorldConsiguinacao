// Read-only discovery in an existing analyzed program.
//@category Analysis
import ghidra.app.script.GhidraScript;
import ghidra.program.model.listing.*;
import ghidra.program.model.symbol.*;
import java.io.*;

public class DiscoverConsignment extends GhidraScript {
    public void run() throws Exception {
        File dir=new File(getScriptArgs()[0]);
        if(dir.exists() || !dir.mkdirs()) throw new IOException("New output directory required");
        try(PrintWriter out=new PrintWriter(new File(dir,"discovery.tsv"),"UTF-8")) {
            out.println("sha256\t"+currentProgram.getExecutableSHA256());
            out.println("image_base\t"+currentProgram.getImageBase());
            DataIterator it=currentProgram.getListing().getDefinedData(true);
            while(it.hasNext()) {
                monitor.checkCancelled(); Data d=it.next(); Object v=d.getValue();
                if(!(v instanceof String)) continue;
                String s=(String)v;
                if(s.length()>300 || !s.matches("(?is).*(ShopItemList|OfflineShop|PShopListItem|DlgShop.*List|PShopItemEntry).*")) continue;
                out.println("STRING\t"+d.getAddress()+"\t"+s.replace('\t',' ').replace('\n',' '));
                int count=0;
                for(Reference r:getReferencesTo(d.getAddress())) {
                    Function f=getFunctionContaining(r.getFromAddress());
                    out.println("XREF\t"+d.getAddress()+"\t"+r.getFromAddress()+"\t"+(f==null?"-":f.getEntryPoint()));
                    if(++count>=40) break;
                }
            }
        }
        println("READ_ONLY_CONSIGNMENT "+dir);
    }
}
