import { Box, CssBaseline } from "@mui/material";
import { styled } from "@mui/material/styles";
import AppBarCustom from "./appbar";

interface LayoutProps {
    children: React.ReactNode;
}

const Main = styled('main')({});

export const Layout = (children: LayoutProps) => {
  return (
    <>
        <CssBaseline />
        <Main sx={{mt:0}}>
            <AppBarCustom />
            <Box sx={theme => theme.mixins.toolbar} />
            {children.children}
        </Main>
    </>
  );
}