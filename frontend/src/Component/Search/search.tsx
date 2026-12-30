
import type { JSX } from "react/jsx-runtime"

interface Props 
{
  onClick : (e :React.MouseEvent<HTMLButtonElement>) => void;
  handleChange : (e:  React.ChangeEvent<HTMLInputElement>) => void;
  search : string | undefined
}

const Search : React.FC<Props> = ({onClick, handleChange, search}: Props) : JSX.Element => {

  return (
    <div>
      <input value = {search} onChange={handleChange} placeholder="Search for a company..." />
      <button onClick={onClick}>Search</button>
    </div>
  )
}

export default Search
