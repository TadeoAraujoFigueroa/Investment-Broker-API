
import { useState } from 'react';
import './App.css'
import CardList from './Component/CardList/cardList'
import Search from './Component/Search/search'
import type { CompanySearch } from './company';
import { SearchCompanies } from './api';



function App() {

    const[search, setSearch] = useState<string>("");
    const[searchResponse, setSearchResponse] = useState<CompanySearch[]>([])
    const[searchError, setSearchError] = useState<string>("");

    const handleChange = (e: React.ChangeEvent<HTMLInputElement>) => {
        setSearch(e.target.value);
    }

    const onClick = async (e : React.MouseEvent<HTMLButtonElement>) => {

        const response = await SearchCompanies(search);

        //type narrowing
        if(typeof response === "string"){
          setSearchError("Error in the search");
        }
        else if(Array.isArray(response)){
          setSearchResponse(response);
        }
        console.log(searchResponse);
        
    }

  return (
    <div className="App">
      <Search onClick={onClick} handleChange={handleChange} search={search}/>
      {searchError && <h1>{searchError}</h1>}
      <CardList />
    </div>
  )
}

export default App
