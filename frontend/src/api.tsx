import axios from "axios";
import type { CompanySearch } from "./company";

interface SearchResponse {
    data: CompanySearch[];
}
export const SearchCompanies = async (search: string) => {

    try {       
    const API_KEY = import.meta.env.VITE_FM_API_KEY;
    console.log("API KEY EXISTS: ", !!API_KEY);
    const data = await axios.get<SearchResponse>("https://financialmodelingprep.com/stable/search-symbol",
        {
            params: {
                query: search,
                apikey: API_KEY
            }
            
        }        
    );

    console.log(data.data);
    return data.data;
    }
    catch (error) {
        if(axios.isAxiosError(error)){console.log("error message:", error.message); return error.message;}
        else{console.log("An unexpected error happened"); return "Unexpected error";}
    }

}